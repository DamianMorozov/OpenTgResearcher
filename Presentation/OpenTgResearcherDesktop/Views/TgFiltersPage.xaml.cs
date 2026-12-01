namespace OpenTgResearcherDesktop.Views;

public sealed partial class TgFiltersPage
{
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
        Localizer.Get().LanguageChanged += OnLanguageChanged;
    }

    // Снимаем подписку при уходе со страницы
    private void OnFiltersUnloaded(object sender, RoutedEventArgs e) => Localizer.Get().LanguageChanged -= OnLanguageChanged;

    // Обновляем локализованные строки в потоке интерфейса
    private void OnLanguageChanged(object? sender, LanguageChangedEventArgs e) => DispatcherQueue.TryEnqueue(ViewModel.RefreshRules);
}
