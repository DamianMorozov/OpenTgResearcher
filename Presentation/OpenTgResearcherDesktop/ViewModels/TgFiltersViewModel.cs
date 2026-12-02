namespace OpenTgResearcherDesktop.ViewModels;

public sealed partial class TgFiltersViewModel : TgPageViewModelBase
{
    #region Fields, properties, constructor

	[ObservableProperty]
	public partial ObservableCollection<TgEfFilterDto> Dtos { get; private set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EnabledCount), nameof(RuleCount), nameof(IsRegistryEmpty))]
    public partial IReadOnlyList<TgFilterRuleRow> Rules { get; private set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedRule))]
    public partial TgFilterRuleRow? SelectedRule { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditing))]
    public partial TgFilterEditor? Editor { get; private set; }

    public bool IsEditing => Editor is not null;
    public int EnabledCount => Rules.Count(rule => rule.IsEnabled);
    public string RuleCount => string.Format("FilterRegistryCount".GetLocalizedResource(), Rules.Count, EnabledCount);
    public bool IsRegistryEmpty => Rules.Count == 0;
    public bool HasSelectedRule => SelectedRule is not null;
    public IAsyncRelayCommand AddStandardFiltersCommand { get; }
    public IRelayCommand AddFilterCommand { get; }
    public IRelayCommand EditFilterCommand { get; }
    public IAsyncRelayCommand DeleteFilterCommand { get; }
    public IAsyncRelayCommand SaveFilterCommand { get; }
    public IRelayCommand CancelFilterCommand { get; }
	public IAsyncRelayCommand LoadDataStorageCommand { get; }
	public IAsyncRelayCommand ClearViewCommand { get; }
	public IAsyncRelayCommand DefaultSortCommand { get; }

	public TgFiltersViewModel(ILoadStateService loadStateService, ITgSettingsService settingsService, INavigationService navigationService, 
        ILogger<TgFiltersViewModel> logger) : base(loadStateService, settingsService, navigationService, logger, nameof(TgFiltersViewModel))
	{
		// Commands
		ClearViewCommand = new AsyncRelayCommand(ClearViewAsync);
		DefaultSortCommand = new AsyncRelayCommand(DefaultSortAsync);
		LoadDataStorageCommand = new AsyncRelayCommand(LoadDataStorageAsync);
        AddStandardFiltersCommand = new AsyncRelayCommand(() => ContentDialogAsync(AddStandardFiltersAsync,
            "FilterRegistryAddStandardConfirm".GetLocalizedResource(), TgEnumLoadDesktopType.Storage));
        AddFilterCommand = new RelayCommand(() => OpenEditor(null));
        EditFilterCommand = new RelayCommand(() => { if (SelectedRule is { } rule) EditRule(rule); });
        DeleteFilterCommand = new AsyncRelayCommand(() => SelectedRule is { } rule ? DeleteRuleAsync(rule) : Task.CompletedTask);
        SaveFilterCommand = new AsyncRelayCommand(SaveEditorAsync);
        CancelFilterCommand = new RelayCommand(() => Editor = null);
	}

	#endregion

	#region Methods

	public override async Task OnNavigatedToAsync(NavigationEventArgs? e) => await LoadStorageDataAsync(async () =>
	{
		await LoadDataStorageCoreAsync();
		await ReloadUiAsync();
	});

    /// <summary> Обновляет подписи реестра, сохраняя выбранное правило </summary>
    public void RefreshRules()
    {
        var uid = SelectedRule?.Uid;
        var rules = Dtos.Select(dto => new TgFilterRuleRow(dto)).ToList();
        Rules = rules;
        SelectedRule = rules.FirstOrDefault(rule => rule.Uid == uid) ?? rules.FirstOrDefault();
    }

    /// <summary> Сохраняет состояние правила и обновляет счётчик включённых фильтров </summary>
    public Task SetRuleEnabledAsync(TgFilterRuleRow rule, bool isEnabled) => LoadStorageDataAsync(async () =>
    {
        if (!SettingsService.IsExistsAppStorage || rule.IsEnabled == isEnabled || !Rules.Contains(rule)) return;

        using var repository = new TgEfFilterRepository();
        await repository.SetEnabledAsync(rule.Uid, isEnabled);
        Rules.FirstOrDefault(current => current.Uid == rule.Uid)?.SetEnabled(isEnabled);
        OnPropertyChanged(nameof(EnabledCount));
        OnPropertyChanged(nameof(RuleCount));
    });

    // Сохраняем пользовательское правило и выделяем его в реестре
    private async Task<bool> SaveRuleAsync(TgEfFilterDto dto)
    {
        var saved = false;
        await LoadStorageDataAsync(async () =>
        {
            if (!SettingsService.IsExistsAppStorage) return;

            using var repository = new TgEfFilterRepository();
            await repository.SaveAsync(dto);
            saved = true;
            SetOrderData(await repository.GetListDtosAsync());
            SelectedRule = Rules.FirstOrDefault(rule => rule.Uid == dto.Uid);
        });
        return saved;
    }

    // Проверяем и сохраняем черновик открытого редактора
    private async Task SaveEditorAsync()
    {
        if (Editor is not { } editor) return;

        var validation = PrepareCustomRule(editor.Uid, editor.Name, editor.Extensions, editor.MaxSize,
            (TgEnumFileSizeType)editor.SizeUnitIndex, editor.IsEnabled, out var draft, editor.FilterType);
        if (validation is not null)
        {
            editor.Error = validation.GetLocalizedResource();
            return;
        }
        editor.Error = string.Empty;
        if (await SaveRuleAsync(draft!))
            Editor = null;
        else
            editor.Error = "FilterRegistryRuleSaveError".GetLocalizedResource();
    }

    /// <summary> Выбирает строку и открывает её для редактирования </summary>
    public void EditRule(TgFilterRuleRow rule)
    {
        SelectedRule = rule;
        OpenEditor(rule.Data);
    }

    // Создаём отдельный черновик, чтобы закрытие редактора не меняло сохранённое правило
    private void OpenEditor(TgEfFilterDto? existing)
    {
        if (SettingsService.IsExistsAppStorage && Editor is null)
            Editor = new(existing);
    }

    // Запрашиваем подтверждение и удаляем выбранное правило из хранилища
    private Task DeleteRuleAsync(TgFilterRuleRow rule) => ContentDialogAsync(async () =>
    {
        if (!SettingsService.IsExistsAppStorage) return;

        using var repository = new TgEfFilterRepository();
        await repository.DeleteAsync(filter => filter.Uid == rule.Uid);
        SetOrderData(await repository.GetListDtosAsync());
    }, string.Format("FilterRegistryDeleteConfirm".GetLocalizedResource(), rule.DisplayName), TgEnumLoadDesktopType.Storage);

    // Нормализуем условия и проверяем предел размера без переполнения при переводе в байты
    internal static string? PrepareCustomRule(Guid? uid, string name, string extensions, string maxSize, TgEnumFileSizeType sizeType,
        bool isEnabled, out TgEfFilterDto? dto, TgEnumFilterType filterType = TgEnumFilterType.Custom)
    {
        dto = null;
        name = name.Trim();
        if (name.Length is 0 or > 128) return "FilterRegistryRuleNameError";

        var sizeOnly = filterType is TgEnumFilterType.MinSize or TgEnumFilterType.MaxSize;
        var hasSize = sizeOnly || filterType == TgEnumFilterType.Custom;
        var mask = sizeOnly ? string.Empty : extensions.Trim();
        if (filterType is TgEnumFilterType.Custom or TgEnumFilterType.AllowedExtensions or TgEnumFilterType.MediaCategory or TgEnumFilterType.BlockAnimations)
        {
            var parts = mask.Split([',', ';'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(extension => extension.TrimStart('.').ToLowerInvariant()).Distinct().ToArray();
            mask = string.Join(", ", parts);
            if (mask.Length > 128 || parts.Any(extension => extension.Length == 0 ||
                extension.Any(c => !char.IsLetterOrDigit(c) && c is not '-' and not '_' and not '+')))
                return "FilterRegistryRuleExtensionsError";
        }
        if (!hasSize && mask.Length is 0 or > 128) return "FilterRegistryRuleMaskError";

        var size = 0L;
        if (hasSize && (!Enum.IsDefined(sizeType) || (sizeOnly || !string.IsNullOrWhiteSpace(maxSize)) &&
            (!long.TryParse(maxSize, out size) || size < 0 || size > (long.MaxValue >> (10 * (int)sizeType)))))
            return "FilterRegistryRuleSizeError";
        if (filterType == TgEnumFilterType.Custom && size == 0 && mask.Length == 0) return "FilterRegistryRuleConditionError";

        dto = new()
        {
            Uid = uid ?? Guid.NewGuid(), FilterType = filterType, Name = name, Mask = mask,
            Size = size, SizeType = sizeType, IsEnabled = isEnabled,
        };
        return null;
    }

    // Заменяем содержимое реестра после чтения или очистки
    private void SetOrderData(IEnumerable<TgEfFilterDto> dtos)
    {
        Dtos = [.. dtos.OrderBy(dto => dto.Name, StringComparer.CurrentCultureIgnoreCase)];
        RefreshRules();
    }

	private async Task ClearViewAsync() => 
        await ContentDialogAsync(ClearDataStorageCoreAsync, TgResourceExtensions.AskDataClear(), TgEnumLoadDesktopType.Storage);

	private async Task ClearDataStorageCoreAsync()
	{
		SetOrderData([]);
		await Task.CompletedTask;
	}

	private async Task LoadDataStorageAsync() => 
        await ContentDialogAsync(LoadDataStorageCoreAsync, TgResourceExtensions.AskLoading(), TgEnumLoadDesktopType.Storage);

	private async Task LoadDataStorageCoreAsync()
	{
		if (!SettingsService.IsExistsAppStorage)
        {
            SetOrderData([]);
            return;
        }
        using var reader = IsOnlineProcessing ? new TgEfFilterRepository() : null;
        var dtos = await (reader ?? App.BusinessLogicManager.StorageManager.FilterRepository).GetListDtosAsync();
		SetOrderData(dtos);
	}

    // Устанавливаем стандартный набор и заменяем предыдущий общий пресет
    private async Task AddStandardFiltersAsync()
    {
        if (!SettingsService.IsExistsAppStorage) return;

        using var repository = new TgEfFilterRepository();
        TgEfFilterDto[] standardRules = [
            new() { Uid = new("ed5e4257-87a2-46c5-a20c-da961d7c870c"), Name = "FilterRegistryStandardMaximum".GetLocalizedResource(),
                IsEnabled = true, FilterType = TgEnumFilterType.MaxSize, Size = 1, SizeType = TgEnumFileSizeType.GBytes },
            new() { Uid = new("3b245872-40be-4c54-a196-e6d042a68295"), Name = "FilterRegistryStandardPhotos".GetLocalizedResource(),
                IsEnabled = true, FilterType = TgEnumFilterType.MediaCategory, Mask = "jpg, jpeg, png, bmp, tif, tiff, heic, heif" },
            new() { Uid = new("8b6b896c-bb17-44aa-aec0-412048f4514a"), Name = "FilterRegistryStandardBooks".GetLocalizedResource(),
                IsEnabled = true, FilterType = TgEnumFilterType.MediaCategory, Mask = "pdf, epub, fb2, mobi, azw, azw3, djvu, djv" },
            new() { Uid = new("09886bcf-91ed-4656-93cc-85972213ab58"), Name = "FilterRegistryStandardText".GetLocalizedResource(),
                IsEnabled = true, FilterType = TgEnumFilterType.MediaCategory, Mask = "txt, md, rtf, csv, log" },
            new() { Uid = new("0e1e2d41-753e-470f-8093-1153176c1487"), Name = "FilterRegistryStandardBlockAnimations".GetLocalizedResource(),
                IsEnabled = true, FilterType = TgEnumFilterType.BlockAnimations, Mask = "gif, apng, tgs" },
        ];
        await repository.ApplyStandardRulesAsync(standardRules, legacyExtensionsUid: new("4a1f5a1a-6c8c-4368-a944-851cc890d1e4"));
        SetOrderData(await repository.GetListDtosAsync());
    }

	private async Task DefaultSortAsync()
	{
		SetOrderData(Dtos);
		await Task.CompletedTask;
	}

	#endregion
}

/// <summary> Черновик пользовательского фильтра для диалога редактирования </summary>
public sealed partial class TgFilterEditor(TgEfFilterDto? existing) : ObservableObject
{
    internal Guid? Uid => existing?.Uid;
    internal TgEnumFilterType FilterType => existing?.FilterType is { } type && type != TgEnumFilterType.None ? type : TgEnumFilterType.Custom;
    public bool HasSize => FilterType is TgEnumFilterType.Custom or TgEnumFilterType.MinSize or TgEnumFilterType.MaxSize;
    public bool HasMask => FilterType is not (TgEnumFilterType.MinSize or TgEnumFilterType.MaxSize);
    public string Title => (Uid is null ? "FilterRegistryAddRule.Text" : "FilterRegistryEditRule.Text").GetLocalizedResource();
    public string CancelLabel => "CancelButton".GetLocalizedResource();
    public string NameHeader => "FilterRegistryRuleName".GetLocalizedResource();
    public string ExtensionsHeader => (FilterType switch
    {
        TgEnumFilterType.Custom or TgEnumFilterType.AllowedExtensions or TgEnumFilterType.MediaCategory => "FilterRegistryRuleExtensions",
        TgEnumFilterType.BlockAnimations => "FilterRegistryRuleBlockedExtensions",
        _ => $"FilterRegistryType{FilterType}",
    }).GetLocalizedResource();
    public string ExtensionsExample => FilterType switch
    {
        TgEnumFilterType.Custom or TgEnumFilterType.AllowedExtensions or TgEnumFilterType.MediaCategory => ".jpg, .pdf, .txt",
        TgEnumFilterType.BlockAnimations => ".gif, .apng, .tgs",
        _ => string.Empty,
    };
    public string SizeHeader => (FilterType == TgEnumFilterType.Custom ? "FilterRegistryRuleMaxSize" : $"FilterRegistryType{FilterType}").GetLocalizedResource();
    public string UnitHeader => "FilterRegistryRuleSizeUnit".GetLocalizedResource();
    public string EnabledHeader => "FilterRegistryRuleEnabled".GetLocalizedResource();
    public string[] SizeUnits { get; } = [.. Enum.GetValues<TgEnumFileSizeType>().Select(unit => $"FilterRegistryUnit{unit}".GetLocalizedResource())];
    public string Name { get; set; } = existing?.Name ?? string.Empty;
    public string Extensions { get; set; } = existing?.Mask ?? string.Empty;
    public string MaxSize { get; set; } = existing is { Size: > 0 } or { FilterType: TgEnumFilterType.MinSize or TgEnumFilterType.MaxSize }
        ? existing.Size.ToString(CultureInfo.CurrentCulture) : string.Empty;
    public int SizeUnitIndex { get; set; } = (int)(existing?.SizeType ?? TgEnumFileSizeType.MBytes);
    public bool IsEnabled { get; set; } = existing?.IsEnabled ?? true;
    public bool HasError => Error.Length > 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    public partial string Error { get; internal set; } = string.Empty;
}

/// <summary> Строка реестра и сведения о сохранённом фильтре </summary>
public sealed class TgFilterRuleRow(TgEfFilterDto dto) : ObservableObject
{
    internal TgEfFilterDto Data => dto;
    public Guid Uid => dto.Uid;
    public bool IsEnabled => dto.IsEnabled;
    public string Type => $"FilterRegistryType{dto.FilterType}".GetLocalizedResource();
    public string DisplayName => string.IsNullOrWhiteSpace(dto.Name) ? Type : dto.Name;
    public string Status => (IsEnabled ? "FilterRegistryEnabled" : "FilterRegistryDisabled").GetLocalizedResource();
    public string Condition => dto.FilterType switch
    {
        TgEnumFilterType.MinSize => string.Format("FilterRegistryMin".GetLocalizedResource(), Size),
        TgEnumFilterType.MaxSize => string.Format("FilterRegistryMax".GetLocalizedResource(), Size),
        TgEnumFilterType.AllowedExtensions or TgEnumFilterType.MediaCategory => dto.Mask,
        TgEnumFilterType.BlockAnimations => string.Format("FilterRegistryAnimationCondition".GetLocalizedResource(), dto.Mask),
        TgEnumFilterType.Custom when dto.Size > 0 && dto.Mask.Length > 0 => $"{string.Format("FilterRegistryMax".GetLocalizedResource(), Size)} · {dto.Mask}",
        TgEnumFilterType.Custom when dto.Size > 0 => string.Format("FilterRegistryMax".GetLocalizedResource(), Size),
        TgEnumFilterType.Custom => dto.Mask,
        TgEnumFilterType.SingleName or TgEnumFilterType.SingleExtension or TgEnumFilterType.MultiName or TgEnumFilterType.MultiExtension
            when !string.IsNullOrWhiteSpace(dto.Mask) => dto.Mask,
        _ => "FilterRegistryNoCondition".GetLocalizedResource(),
    };

    private string Size => $"{dto.Size:N0} {($"FilterRegistryUnit{dto.SizeType}").GetLocalizedResource()}";

    // Обновляем привязки строки только после записи в хранилище
    internal void SetEnabled(bool isEnabled)
    {
        dto.IsEnabled = isEnabled;
        OnPropertyChanged(nameof(IsEnabled));
        OnPropertyChanged(nameof(Status));
    }
}
