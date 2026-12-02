namespace OpenTgResearcherDesktop.ChatSelfTests;

// Проверяем просмотр локальных разделов при активном парсинге и занятых репозиториях
internal static partial class Program
{
    private static IEnumerable<(string Name, Func<Task> Run)> GetPageAvailabilityTests() =>
    [
        ("PagesRemainVisibleWhileParsing", PagesRemainVisibleWhileParsingAsync),
        ("StorageTablesReadWhileParserBusy", StorageTablesReadWhileParserBusyAsync),
        ("FiltersReadWhileParserBusy", FiltersReadWhileParserBusyAsync),
        ("FilterRegistryShowsSelectedRule", FilterRegistryShowsSelectedRuleAsync),
        ("FilterRegistryTogglesIndividualRules", FilterRegistryTogglesIndividualRulesAsync),
        ("FilterRegistryCustomRuleActions", FilterRegistryCustomRuleActionsAsync),
        ("StandardFiltersPreserveExistingRules", StandardFiltersPreserveExistingRulesAsync),
        ("StandardFiltersUpgradePreviousPreset", StandardFiltersUpgradePreviousPresetAsync),
        ("StoriesReadWhileParserBusy", StoriesReadWhileParserBusyAsync),
        ("UsersReadWhileParserBusy", UsersReadWhileParserBusyAsync),
    ];

    // Общая операция не должна скрывать содержимое и команды другого раздела
    private static Task PagesRemainVisibleWhileParsingAsync()
    {
        foreach (var name in new[] { "TgStoragePage", "TgStorageTablesPage", "TgStorageConfigurationPage", "TgStorageAdvancedPage",
            "TgClientConnectionPage", "TgFiltersPage", "TgStoriesPage", "TgUsersPage" })
        {
            var page = ReadMarkup($"{name}.xaml");
            Assert(!page.Descendants().Attributes().Any(a => a.Name.LocalName is "IsEnabled" or "Visibility"
                && (a.Value.Contains("IsOnlineProcessing") || a.Value.Contains("IsStorageProcessing"))),
                $"{name}: содержимое скрывается общей операцией другого раздела");
        }
        return Task.CompletedTask;
    }

    // Таблицы и число записей доступны до освобождения контекста фоновой операции
    private static async Task StorageTablesReadWhileParserBusyAsync()
    {
        var vm = new TgStorageTablesViewModel(_state, _settings, _navigation, null!);
        await OpenWhileParsingAsync(ct => App.BusinessLogicManager.StorageManager.SourceRepository.GetCountAsync(ct: ct),
            () => vm.OnNavigatedToAsync(null), () => CheckPageRows(vm.Errors,
                vm.StorageTableDtos.SingleOrDefault(x => x.Name == "Chats")?.RecordsCount == 1));
    }

    // Читаем реальные фильтры отдельным запросом, пока исходный репозиторий занят
    private static async Task FiltersReadWhileParserBusyAsync()
    {
        using var filters = new TgEfFilterRepository();
        await filters.SaveAsync(new TgStorage.Domain.Filters.TgEfFilterDto
        { Uid = Guid.NewGuid(), Name = "filter-for-reading", FilterType = Enum.GetValues<TgEnumFilterType>().First(x => (int)x != 0) });
        var vm = new TgFiltersViewModel(_state, _settings, _navigation, null!);
        await OpenWhileParsingAsync(ct => App.BusinessLogicManager.StorageManager.FilterRepository.GetCountAsync(ct: ct),
            () => vm.OnNavigatedToAsync(null), () => CheckPageRows(vm.Errors, vm.Dtos.Any(x => x.Name == "filter-for-reading")));
    }

    // Сохраняем выбранное правило при чтении и проверяем очистку только просмотра
    private static async Task FilterRegistryShowsSelectedRuleAsync()
    {
        using var repository = new TgEfFilterRepository();
        await repository.SaveAsync(new TgEfFilterDto
        {
            Uid = Guid.NewGuid(), Name = "A extensions", FilterType = TgEnumFilterType.MultiExtension, Mask = ".mp4, .mkv", IsEnabled = true,
        });
        await repository.SaveAsync(new TgEfFilterDto
        {
            Uid = Guid.NewGuid(), Name = "Z size", FilterType = TgEnumFilterType.MaxSize, Size = 500, SizeType = TgEnumFileSizeType.MBytes,
        });
        var vm = new TgFiltersViewModel(_state, _settings, _navigation, null!);
        await vm.OnNavigatedToAsync(null);
        Assert(vm.Rules.Count == 2 && vm.EnabledCount == 1 && vm.SelectedRule?.DisplayName == "A extensions",
            "Реестр должен показать правила по имени, выбрать первое и посчитать включённые");
        vm.SelectedRule = vm.Rules[1];
        var selected = vm.SelectedRule.Uid;
        await vm.OnNavigatedToAsync(null);
        Assert(vm.SelectedRule?.Uid == selected && vm.SelectedRule.Condition.Contains("500") && vm.SelectedRule.Condition.Contains("МБ"),
            "Перезагрузка потеряла выбор или единицу измерения размера");
        await vm.ClearViewCommand.ExecuteAsync(null);
        Assert(vm.Rules.Count == 0 && vm.SelectedRule is null && await repository.GetCountAsync() == 2,
            "Очистка должна сбросить просмотр и сохранить правила в базе");
    }

    // Проверяем переключатели, сохранение состояния и обновление реестра
    private static async Task FilterRegistryTogglesIndividualRulesAsync()
    {
        var page = ReadMarkup("TgFiltersPage.xaml");
        Assert(page.Descendants().Any(element => element.Name.LocalName == "ToggleSwitch"
            && element.Ancestors().Any(parent => parent.Name.LocalName == "DataTemplate")
            && element.Attribute("Toggled")?.Value == "OnFilterToggled"
            && element.Attribute("IsOn")?.Value.Contains("IsEnabled, Mode=OneWay") == true),
            "В каждой строке должен быть переключатель состояния фильтра");
        using var repository = new TgEfFilterRepository();
        await repository.SaveAsync(new TgEfFilterDto
        {
            Uid = Guid.NewGuid(), Name = "Existing", FilterType = TgEnumFilterType.SingleExtension, Mask = "zip", IsEnabled = true,
        });
        var vm = new TgFiltersViewModel(_state, _settings, _navigation, null!);
        await vm.AddStandardFiltersCommand.ExecuteAsync(null);
        var rule = vm.Rules.Single(row => row.DisplayName == "Existing");
        vm.SelectedRule = rule;
        var before = rule.Status;
        var updatedCount = false;
        vm.PropertyChanged += (_, e) => updatedCount |= e.PropertyName == nameof(vm.RuleCount);

        await vm.SetRuleEnabledAsync(rule, isEnabled: false);
        var saved = await repository.GetListDtosAsync();
        Assert(saved.Count == 6 && saved.Single(x => x.Uid == rule.Uid) is { IsEnabled: false, Mask: "zip" }
            && saved.Where(x => x.Uid != rule.Uid).All(x => x.IsEnabled), "В базе должно измениться только состояние выбранного правила");
        Assert(vm.Errors.Count == 0 && vm.EnabledCount == 5 && updatedCount && ReferenceEquals(vm.SelectedRule, rule)
            && !rule.IsEnabled && rule.Status != before, "Выбор, счётчик и сведения должны отразить сохранённое состояние");

        var reopened = new TgFiltersViewModel(_state, _settings, _navigation, null!);
        await reopened.OnNavigatedToAsync(null);
        rule = reopened.Rules.Single(row => row.Uid == rule.Uid);
        Assert(!rule.IsEnabled && reopened.EnabledCount == 5, "После повторного открытия состояние должно сохраниться");
        await reopened.SetRuleEnabledAsync(rule, isEnabled: true);
        Assert(reopened.Errors.Count == 0 && reopened.EnabledCount == 6 && rule.IsEnabled
            && (await repository.GetListDtosAsync()).All(x => x.IsEnabled), "Выключенное правило должно снова включаться");
    }

    // Проверяем доступность операций реестра и пустое начальное состояние сущности
    private static async Task FilterRegistryCustomRuleActionsAsync()
    {
        var page = ReadMarkup("TgFiltersPage.xaml");
        foreach (var action in new[] { "AddFilterCommand", "EditFilterCommand", "DeleteFilterCommand" })
            Assert(page.Descendants().Any(element => element.Name.LocalName == "Button" && element.Attribute("Command")?.Value == $"{{x:Bind ViewModel.{action}}}"),
                $"На странице отсутствует команда {action}");
        Assert(page.Descendants().Any(element => element.Attribute("DoubleTapped")?.Value == "OnFilterDoubleTapped"),
            "Строка фильтра должна открывать редактор двойным щелчком");
        var editorDialog = page.Descendants().SingleOrDefault(element => element.Name.LocalName == "ContentDialog"
            && element.Attribute("AutomationProperties.AutomationId")?.Value == "FilterRegistryEditor");
        Assert(editorDialog?.Descendants().Any(element => element.Name.LocalName == "Button"
            && element.Attribute("Command")?.Value == "{x:Bind ViewModel.SaveFilterCommand}") == true,
            "Кнопка сохранения должна находиться внутри всплывающего редактора");
        var editorScroll = editorDialog?.Descendants().Single(element => element.Name.LocalName == "ScrollViewer");
        Assert(editorScroll?.Attribute("VerticalScrollBarVisibility")?.Value == "Auto"
            && editorScroll.Attribute("Height") is null && editorScroll.Attribute("MaxHeight") is null,
            "Высота формы должна зависеть от содержимого и доступного места в окне");
        var empty = new TgStorage.Domain.Filters.TgEfFilterEntity();
        Assert(empty.Name.Length == 0 && empty.Mask.Length == 0 && !empty.IsEnabled, "Пустая сущность не должна задавать активное правило");
        Assert(TgFiltersViewModel.PrepareCustomRule(null, "Checks", "", "", TgEnumFileSizeType.MBytes, true, out _) is not null,
            "Пользовательскому правилу нужно хотя бы одно условие");
        Assert(TgFiltersViewModel.PrepareCustomRule(null, "Checks", "jp*", "10", TgEnumFileSizeType.MBytes, true, out _) is not null,
            "Маска не должна восприниматься как расширение");
        Assert(TgFiltersViewModel.PrepareCustomRule(null, "Checks", "jpg", long.MaxValue.ToString(), TgEnumFileSizeType.TBytes, true, out _) is not null,
            "Предел размера не должен переполняться при переводе в байты");

        var vm = new TgFiltersViewModel(_state, _settings, _navigation, null!);
        Assert(TgFiltersViewModel.PrepareCustomRule(null, " Download ", ".JPG, pdf; JPG", "10", TgEnumFileSizeType.MBytes, true, out var draft)
            is null && draft is { Name: "Download", Mask: "jpg, pdf" }, "Условия должны сохраняться в нормализованном виде");
        vm.AddFilterCommand.Execute(null);
        var editor = vm.Editor!;
        await vm.SaveFilterCommand.ExecuteAsync(null);
        Assert(vm.IsEditing && editor.HasError, "Пустой черновик должен остаться в редакторе с сообщением");
        editor.Name = draft!.Name;
        editor.Extensions = draft.Mask;
        editor.MaxSize = "10";
        _settings.IsExistsAppStorage = false;
        try
        {
            await vm.SaveFilterCommand.ExecuteAsync(null);
            Assert(vm.IsEditing && editor.HasError && editor.Name == draft.Name && editor.MaxSize == "10",
                "При недоступном хранилище редактор должен сохранить введённые значения для повторной попытки");
        }
        finally { _settings.IsExistsAppStorage = true; }
        await vm.SaveFilterCommand.ExecuteAsync(null);
        var uid = vm.SelectedRule?.Uid ?? Guid.Empty;
        Assert(!vm.IsEditing && uid != Guid.Empty && vm.Errors.Count == 0 && vm.SelectedRule?.Condition.Contains("jpg, pdf") == true && vm.EnabledCount == 1,
            "Созданное правило должно появиться в реестре");

        using var repository = new TgEfFilterRepository();
        using var files = new MediaFixture();
        typeof(TgConnectClientBase).GetField("_filters", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(files.Connection, await repository.GetListDtosAsync());
        const long limit = 10L * 1024 * 1024;
        Assert(files.Connection.CheckFileAtFilter("first.JPG", "JPG", limit) && files.Connection.CheckFileAtFilter("book.pdf", "pdf", 1) &&
            !files.Connection.CheckFileAtFilter("large.jpg", "jpg", limit + 1) && !files.Connection.CheckFileAtFilter("text.txt", "txt", 1),
            "Размер и расширение должны проверяться одновременно");

        vm.EditFilterCommand.Execute(null);
        Assert(vm.Editor is { Name: "Download", Extensions: "jpg, pdf", MaxSize: "10", IsEnabled: true },
            "Редактор должен открыться с сохранёнными полями");
        vm.Editor!.Name = "Unsaved";
        vm.CancelFilterCommand.Execute(null);
        Assert(vm.Editor is null && vm.SelectedRule?.DisplayName == "Download", "Закрытие редактора должно отбросить черновик");

        vm.EditFilterCommand.Execute(null);
        editor = vm.Editor!;
        editor.Name = "Text files";
        editor.Extensions = ".txt";
        editor.MaxSize = "2";
        editor.SizeUnitIndex = (int)TgEnumFileSizeType.KBytes;
        editor.IsEnabled = false;
        await vm.SaveFilterCommand.ExecuteAsync(null);
        var reopened = new TgFiltersViewModel(_state, _settings, _navigation, null!);
        await reopened.OnNavigatedToAsync(null);
        var rule = reopened.Rules.Single();
        Assert(rule.Uid == uid && !rule.IsEnabled && rule.DisplayName == "Text files" && rule.Data is { Mask: "txt", SizeAtBytes: 2048 },
            "После переоткрытия должны отображаться сохранённые изменения");

        await reopened.AddStandardFiltersCommand.ExecuteAsync(null);
        var maxRule = reopened.Rules.Single(row => row.Data.FilterType == TgEnumFilterType.MaxSize);
        reopened.EditRule(maxRule);
        Assert(reopened.SelectedRule == maxRule && reopened.Editor is { HasSize: true, HasMask: false, MaxSize: "1" },
            "Двойной щелчок должен открыть редактор указанной строки с полями её исходного типа");
        reopened.Editor!.MaxSize = "150";
        await reopened.SaveFilterCommand.ExecuteAsync(null);
        Assert((await repository.GetListDtosAsync()).Single(x => x.Uid == maxRule.Uid) is { FilterType: TgEnumFilterType.MaxSize, Size: 150 },
            "Редактирование стандартного правила должно сохранить его тип и идентификатор");
        var confirmations = reopened.ConfirmationCount;
        reopened.SelectedRule = reopened.Rules.Single(row => row.Uid == uid);
        await reopened.DeleteFilterCommand.ExecuteAsync(null);
        Assert(reopened.Errors.Count == 0 && reopened.ConfirmationCount == confirmations + 1 && reopened.Rules.Count == 5 &&
            (await repository.GetListDtosAsync()).All(filter => filter.Uid != uid), "Подтверждённое удаление должно затронуть только указанное правило");
    }

    // Стандартный набор добавляется один раз и сохраняет действующие правила и их настройки
    private static async Task StandardFiltersPreserveExistingRulesAsync()
    {
        using var repository = new TgEfFilterRepository();
        var vm = new TgFiltersViewModel(_state, _settings, _navigation, null!);
        Assert(await repository.GetCountAsync() == 0, "Проверка должна начинаться с пустой таблицы фильтров");
        await vm.AddStandardFiltersCommand.ExecuteAsync(null);
        var initialRules = await repository.GetListDtosAsync();
        Assert(initialRules.Count == 5 && vm.Rules.Count == 5 &&
            initialRules.Any(rule => rule is { FilterType: TgEnumFilterType.MaxSize, Size: 1, SizeType: TgEnumFileSizeType.GBytes }) &&
            initialRules.Count(rule => rule is { FilterType: TgEnumFilterType.MediaCategory } && !string.IsNullOrWhiteSpace(rule.Mask)) == 3 &&
            initialRules.Any(rule => rule is { FilterType: TgEnumFilterType.BlockAnimations, Mask: "gif, apng, tgs" }),
            "Кнопка должна создать лимит размера, три категории и запрет анимаций");

        await repository.SaveAsync(new TgEfFilterDto
        {
            Uid = Guid.NewGuid(), Name = "Existing", FilterType = TgEnumFilterType.SingleExtension, Mask = "zip", IsEnabled = true,
        });
        await vm.AddStandardFiltersCommand.ExecuteAsync(null);
        var rules = await repository.GetListDtosAsync();
        var standard = rules.Where(rule => rule.Name != "Existing").ToArray();
        Assert(standard.Length == 5 && vm.Rules.Count == 6 && rules.All(rule => rule.IsEnabled)
            && rules.Single(rule => rule.Name == "Existing").Mask == "zip", "Стандартный набор должен добавить два включённых правила и сохранить пользовательское");
        using var files = new MediaFixture();
        typeof(TgConnectClientBase).GetField("_filters", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(files.Connection, standard);
        const long limit = 1024L * 1024 * 1024;
        foreach (var extension in new[] { "JPG", ".png", "epub", "pdf", "txt", "md" })
            Assert(files.Connection.CheckFileAtFilter($"file.{extension.TrimStart('.')}", extension, limit), $"Расширение {extension} должно проходить на границе 1 ГБ");
        foreach (var extension in new[] { "gif", "apng", "webp", "tgs", "mp4", "webm", "pngx", "" })
            Assert(!files.Connection.CheckFileAtFilter("file", extension, 1), $"Расширение '{extension}' должно отклоняться");
        Assert(!files.Connection.CheckFileAtFilter("large.jpg", "jpg", limit + 1), "Файл больше 1 ГБ должен отклоняться");
        var getMediaInfo = typeof(TgConnectClientBase).GetMethod("GetMediaInfo", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var document = new TL.Document
        {
            size = 1, mime_type = "image/png", attributes = [new TL.DocumentAttributeFilename { file_name = "image.png" }],
        };
        var media = new TL.MessageMediaDocument { flags = TL.MessageMediaDocument.Flags.has_document, document = document };
        object[] args = [media, files.Settings, new TL.Message { id = 42 }, new TgChatCache(), new TgMessageSettings(), new TgForumTopicSettings()];
        Assert(!string.IsNullOrEmpty(((TgMediaInfoModel)getMediaInfo.Invoke(files.Connection, args)!).LocalNameOnly),
            "Обычный PNG должен проходить фильтр");
        document.mime_type = "image/apng";
        Assert(string.IsNullOrEmpty(((TgMediaInfoModel)getMediaInfo.Invoke(files.Connection, args)!).LocalNameOnly),
            "APNG с расширением PNG должен отклоняться по типу Telegram");
        document.mime_type = "image/png";
        document.attributes = [.. document.attributes, new TL.DocumentAttributeAnimated()];
        Assert(string.IsNullOrEmpty(((TgMediaInfoModel)getMediaInfo.Invoke(files.Connection, args)!).LocalNameOnly),
            "Файл с разрешённым расширением и признаком анимации должен отклоняться");
        var animation = standard.Single(rule => rule.FilterType == TgEnumFilterType.BlockAnimations);
        var photos = standard.Single(rule => rule.FilterType == TgEnumFilterType.MediaCategory && rule.Mask.Contains("jpg"));
        photos.Mask += ", gif";
        Assert(!files.Connection.CheckFileAtFilter("clip.GIF", "GIF", 1), "Запрет должен иметь приоритет над разрешённой категорией");
        animation.IsEnabled = false;
        Assert(files.Connection.CheckFileAtFilter("clip.GIF", "GIF", 1) &&
            !string.IsNullOrEmpty(((TgMediaInfoModel)getMediaInfo.Invoke(files.Connection, args)!).LocalNameOnly),
            "При выключенном запрете разрешённые форматы и метаданные анимации должны пропускаться");
        photos.IsEnabled = false;
        Assert(!files.Connection.CheckFileAtFilter("photo.jpg", "jpg", 1) && files.Connection.CheckFileAtFilter("book.pdf", "pdf", 1),
            "Выключение одной категории не должно влиять на остальные");
        var changed = rules.Single(rule => rule.FilterType == TgEnumFilterType.MaxSize);
        changed.Size = 9;
        changed.IsEnabled = false;
        await repository.SaveAsync(changed);
        await vm.AddStandardFiltersCommand.ExecuteAsync(null);
        rules = await repository.GetListDtosAsync();
        Assert(rules.Count == 6 && rules.Single(rule => rule.Uid == changed.Uid) is { Size: 9, IsEnabled: false },
            "Повторный вызов продублировал набор или перезаписал изменённое правило");
    }

    // Проверяем переход со старого набора без дубликатов, сохраняя выключенные правила
    private static async Task StandardFiltersUpgradePreviousPresetAsync()
    {
        using var repository = new TgEfFilterRepository();
        var oldExtensionsUid = new Guid("4a1f5a1a-6c8c-4368-a944-851cc890d1e4");
        var oldMaximumUid = new Guid("ed5e4257-87a2-46c5-a20c-da961d7c870c");
        await repository.SaveAsync(new TgEfFilterDto
        {
            Uid = oldExtensionsUid, Name = "Фото, книги и текст", FilterType = TgEnumFilterType.AllowedExtensions, Mask = "jpg, pdf, txt",
        });
        await repository.SaveAsync(new TgEfFilterDto
        {
            Uid = oldMaximumUid, Name = "Максимум 100 МБ", FilterType = TgEnumFilterType.MaxSize, Size = 100, SizeType = TgEnumFileSizeType.MBytes,
        });
        var vm = new TgFiltersViewModel(_state, _settings, _navigation, null!);
        await vm.AddStandardFiltersCommand.ExecuteAsync(null);
        var rules = await repository.GetListDtosAsync();
        Assert(vm.Errors.Count == 0 && rules.Count == 5 && rules.All(rule => rule.Uid != oldExtensionsUid && !rule.IsEnabled) &&
            rules.Single(rule => rule.Uid == oldMaximumUid) is { Size: 1, SizeType: TgEnumFileSizeType.GBytes },
            "Старый общий пресет должен быть заменён, прежний лимит обновлён, а выключенные правила должны остаться выключенными");
    }

    // Сторис должны оставаться доступными без ожидания окончания парсинга
    private static async Task StoriesReadWhileParserBusyAsync()
    {
        using var stories = new TgEfStoryRepository();
        await stories.SaveAsync(new TgStorage.Domain.Stories.TgEfStoryDto { Uid = Guid.NewGuid(), Id = 77, FromId = 100, FromName = "story-for-reading" });
        var vm = new TgStoriesViewModel(_state, _settings, _navigation, null!);
        await OpenWhileParsingAsync(ct => App.BusinessLogicManager.StorageManager.StoryRepository.GetCountAsync(ct: ct),
            () => vm.OnNavigatedToAsync(null), () => CheckPageRows(vm.Errors, vm.Rows.Any(x => x.Author == "story-for-reading")));
    }

    // Первая порция контактов и их счётчики читаются без использования занятого контекста
    private static async Task UsersReadWhileParserBusyAsync()
    {
        using var users = new TgEfUserRepository();
        await users.SaveAsync(new TgEfUserDto { Uid = Guid.NewGuid(), Id = 123, FirstName = "contact-for-reading", IsContact = true });
        var vm = new TgUsersViewModel(_state, _settings, _navigation, null!);
        await OpenWhileParsingAsync(ct => App.BusinessLogicManager.StorageManager.UserRepository.GetCountAsync(ct: ct),
            () => vm.OnNavigatedToAsync(null), () => CheckPageRows(vm.Errors, vm.Dtos.Any(x => x.Id == 123)));
    }

    // Удерживаем реальный SQL-запрос, проверяя результат открытия до его освобождения
    private static async Task OpenWhileParsingAsync(Func<CancellationToken, Task<int>> occupy, Func<Task> open, Func<bool> result)
    {
        _state.IsOnlineProcessing = true; _state.IsOnlineReady = true;
        var uid = Guid.NewGuid(); _state.NetworkActivity.Start(uid, TgNetworkOperationKind.Parsing);
        _state.NetworkActivity.SetChat(uid, _source.Id, _source.Title);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        DelayedQueryInterceptor.HoldNext = 1; DelayedQueryInterceptor.Release = release.Task;
        var pending = occupy(default);
        try
        {
            await open().WaitAsync(TimeSpan.FromSeconds(3));
            Assert(result(), "Раздел не загрузил данные до завершения парсинга или зарегистрировал ошибку EF");
            Assert(_state.NetworkActivity.Operations.Single().State == TgNetworkOperationState.Running,
                "Просмотр раздела завершил выполняющийся парсинг");
        }
        finally { release.TrySetResult(); await pending; DelayedQueryInterceptor.HoldNext = 0; DelayedQueryInterceptor.Release = null; }
    }

    // Сохраняем первичную причину отказа загрузки вместо одной проверки пустой коллекции
    private static bool CheckPageRows(IReadOnlyList<Exception> errors, bool hasRows)
    {
        Assert(errors.Count == 0, string.Join(Environment.NewLine, errors.Select(x => x.GetBaseException().Message)));
        return hasRows;
    }
}
