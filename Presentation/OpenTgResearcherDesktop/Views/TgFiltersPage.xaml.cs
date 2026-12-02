namespace OpenTgResearcherDesktop.Views;

public sealed partial class TgFiltersPage
{
    private bool _isEditorDialogOpen;

	#region Fields, properties, constructor

	public override TgFiltersViewModel ViewModel { get; }

	public TgFiltersPage()
	{
		ViewModel = App.GetService<TgFiltersViewModel>();
		
        InitializeComponent();
        DataContext = ViewModel;
        Loaded += OnFiltersLoaded;
        Unloaded += OnFiltersUnloaded;
	}

	#endregion

    // Подключаем обновление динамических подписей при смене языка
    private void OnFiltersLoaded(object sender, RoutedEventArgs e)
    {
        PageLoaded(sender, e);
        ViewModel.RefreshRules();
        ViewModel.PropertyChanged += OnFiltersPropertyChanged;
        Localizer.Get().LanguageChanged += OnLanguageChanged;
    }

    // Снимаем подписку при уходе со страницы
    private void OnFiltersUnloaded(object sender, RoutedEventArgs e)
    {
        ViewModel.PropertyChanged -= OnFiltersPropertyChanged;
        Localizer.Get().LanguageChanged -= OnLanguageChanged;
    }

    // Обновляем локализованные строки в потоке интерфейса
    private void OnLanguageChanged(object? sender, LanguageChangedEventArgs e) => DispatcherQueue.TryEnqueue(ViewModel.RefreshRules);

    // Показываем диалог при открытии черновика и закрываем после сохранения или отмены
    private async void OnFiltersPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ViewModel.Editor)) return;

        if (!ViewModel.IsEditing)
        {
            if (_isEditorDialogOpen) FilterEditorDialog.Hide();
            return;
        }
        if (_isEditorDialogOpen || XamlRoot is not { } root) return;

        _isEditorDialogOpen = true;
        try
        {
            FilterEditorDialog.XamlRoot = root;
            await FilterEditorDialog.ShowAsync();
        }
        catch (Exception ex) { ViewModel.LogError(ex); }
        finally
        {
            _isEditorDialogOpen = false;
            if (ViewModel.IsEditing) ViewModel.CancelFilterCommand.Execute(null);
        }
    }

    // Откладываем закрытие по Esc, пока хранилище записывает правило
    private void OnEditorClosing(ContentDialog sender, ContentDialogClosingEventArgs e) =>
        e.Cancel = ViewModel.IsEditing && ViewModel.SaveFilterCommand.IsRunning;

    // Передаём в редактор строку, по которой щёлкнул пользователь
    private void OnFilterDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        if (ViewModel.IsPageStorageProcessing || sender is not FrameworkElement { DataContext: TgFilterRuleRow rule }) return;

        e.Handled = true;
        ViewModel.EditRule(rule);
    }

    // Сохраняем действие пользователя и восстанавливаем предыдущее состояние при ошибке записи
    private async void OnFilterToggled(object sender, RoutedEventArgs e)
    {
        if (sender is not ToggleSwitch { DataContext: TgFilterRuleRow rule } toggle || toggle.IsOn == rule.IsEnabled) return;

        if (!ViewModel.IsPageStorageProcessing)
            await ViewModel.SetRuleEnabledAsync(rule, toggle.IsOn);

        if (ReferenceEquals(toggle.DataContext, rule) && toggle.IsOn != rule.IsEnabled)
            toggle.IsOn = rule.IsEnabled;
    }
}
