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

    public int EnabledCount => Rules.Count(rule => rule.IsEnabled);
    public string RuleCount => string.Format("FilterRegistryCount".GetLocalizedResource(), Rules.Count, EnabledCount);
    public bool IsRegistryEmpty => Rules.Count == 0;
    public bool HasSelectedRule => SelectedRule is not null;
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

	private async Task DefaultSortAsync()
	{
		SetOrderData(Dtos);
		await Task.CompletedTask;
	}

	#endregion
}

/// <summary> Строка реестра и сведения о сохранённом фильтре </summary>
public sealed class TgFilterRuleRow(TgEfFilterDto dto)
{
    public Guid Uid => dto.Uid;
    public bool IsEnabled => dto.IsEnabled;
    public string Type => $"FilterRegistryType{dto.FilterType}".GetLocalizedResource();
    public string DisplayName => string.IsNullOrWhiteSpace(dto.Name) ? Type : dto.Name;
    public string Status => (IsEnabled ? "FilterRegistryEnabled" : "FilterRegistryDisabled").GetLocalizedResource();
    public string Condition => dto.FilterType switch
    {
        TgEnumFilterType.MinSize => string.Format("FilterRegistryMin".GetLocalizedResource(), Size),
        TgEnumFilterType.MaxSize => string.Format("FilterRegistryMax".GetLocalizedResource(), Size),
        TgEnumFilterType.SingleName or TgEnumFilterType.SingleExtension or TgEnumFilterType.MultiName or TgEnumFilterType.MultiExtension
            when !string.IsNullOrWhiteSpace(dto.Mask) => dto.Mask,
        _ => "FilterRegistryNoCondition".GetLocalizedResource(),
    };

    private string Size => $"{dto.Size:N0} {($"FilterRegistryUnit{dto.SizeType}").GetLocalizedResource()}";
}
