namespace TgStorage.Repositories;

/// <summary> EF filter repository </summary>
public sealed class TgEfFilterRepository : TgEfRepositoryBase<TgEfFilterEntity, TgEfFilterDto>, ITgEfFilterRepository
{
	#region Fields, properties, constructor

	public TgEfFilterRepository() : base() { }

	public TgEfFilterRepository(IWebHostEnvironment webHostEnvironment) : base(webHostEnvironment) { }

    #endregion

    #region Methods

    /// <inheritdoc />
    public override async Task<TgEfStorageResult<TgEfFilterEntity>> GetAsync(TgEfFilterEntity item, bool isReadOnly = true, CancellationToken ct = default)
	{
		// Find by Uid
		var itemFind = await GetQuery(isReadOnly)
			.Where(x => x.Uid == item.Uid)
			.FirstOrDefaultAsync(ct);

		if (itemFind is not null)
			return new(TgEnumEntityState.IsExists, itemFind);

		// Find by FilterType and Name
		itemFind = await GetQuery(isReadOnly).SingleOrDefaultAsync(x => x.FilterType == item.FilterType && x.Name == item.Name, ct);
			
        return itemFind is not null
			? new(TgEnumEntityState.IsExists, itemFind)
			: new TgEfStorageResult<TgEfFilterEntity>(TgEnumEntityState.NotExists);
	}

    /// <inheritdoc />
    public override async Task<TgEfStorageResult<TgEfFilterEntity>> GetByDtoAsync(TgEfFilterDto dto, bool isReadOnly = true, CancellationToken ct = default)
	{
		// Find by Uid
		var itemFind = await GetQuery(isReadOnly)
			.Where(x => x.Uid == dto.Uid)
			.FirstOrDefaultAsync(ct);
		
        if (itemFind is not null)
			return new(TgEnumEntityState.IsExists, itemFind);
		
        // Find by FilterType and Name
		itemFind = await GetQuery(isReadOnly).SingleOrDefaultAsync(x => x.FilterType == dto.FilterType && x.Name == dto.Name, ct);
			
        return itemFind is not null
			? new(TgEnumEntityState.IsExists, itemFind)
			: new TgEfStorageResult<TgEfFilterEntity>(TgEnumEntityState.NotExists);
	}

    /// <inheritdoc />
    public override TgEfStorageResult<TgEfFilterEntity> Get(TgEfFilterEntity item, bool isReadOnly = true)
	{
		// Find by Uid
		var itemFind = GetQuery(isReadOnly)
			.Where(x => x.Uid == item.Uid)
			.FirstOrDefault();
		
        if (itemFind is not null)
			return new(TgEnumEntityState.IsExists, itemFind);
		
        // Find by FilterType and Name
		itemFind = GetQuery(isReadOnly).SingleOrDefault(x => x.FilterType == item.FilterType && x.Name == item.Name);
			
        return itemFind is not null
			? new(TgEnumEntityState.IsExists, itemFind)
			: new TgEfStorageResult<TgEfFilterEntity>(TgEnumEntityState.NotExists);
	}

    /// <inheritdoc />
    public override TgEfStorageResult<TgEfFilterEntity> GetByDto(TgEfFilterDto dto, bool isReadOnly = true)
	{
		// Find by Uid
		var itemFind = GetQuery(isReadOnly)
			.Where(x => x.Uid == dto.Uid)
			.FirstOrDefault();
		if (itemFind is not null)
			return new(TgEnumEntityState.IsExists, itemFind);
		// Find by FilterType and Name
		itemFind = GetQuery(isReadOnly).SingleOrDefault(x => x.FilterType == dto.FilterType && x.Name == dto.Name);
			
        return itemFind is not null
			? new(TgEnumEntityState.IsExists, itemFind)
			: new TgEfStorageResult<TgEfFilterEntity>(TgEnumEntityState.NotExists);
	}

    /// <inheritdoc />
    public override async Task<TgEfStorageResult<TgEfFilterEntity>> GetListAsync(int take, int skip, bool isReadOnly = true, CancellationToken ct = default)
	{
		IList<TgEfFilterEntity> items = take > 0 
			? await GetQuery(isReadOnly).Skip(skip).Take(take).ToListAsync(ct) 
			: await GetQuery(isReadOnly).ToListAsync(ct);
		return new(items.Any() ? TgEnumEntityState.IsExists : TgEnumEntityState.NotExists, items);
	}

    /// <inheritdoc />
    public override async Task<TgEfStorageResult<TgEfFilterEntity>> GetListAsync(int take, int skip, Expression<Func<TgEfFilterEntity, bool>> where, 
        bool isReadOnly = true, CancellationToken ct = default)
	{
		IList<TgEfFilterEntity> items = take > 0
			? await GetQuery(isReadOnly).Where(where).Skip(skip).Take(take).ToListAsync(ct)
			: await GetQuery(isReadOnly).Where(where).ToListAsync(ct);
		
        return new(items.Any() ? TgEnumEntityState.IsExists : TgEnumEntityState.NotExists, items);
	}

    /// <inheritdoc />
    public override async Task<int> GetCountAsync(CancellationToken ct = default) => await EfContext.Filters.AsNoTracking().CountAsync(ct);

    /// <inheritdoc />
    public override async Task<int> GetCountAsync(Expression<Func<TgEfFilterEntity, bool>> where, CancellationToken ct = default) => 
        await EfContext.Filters.AsNoTracking().Where(where).CountAsync(ct);

    /// <inheritdoc />
    public async Task SaveAsync(TgEfFilterDto dto, CancellationToken ct = default)
    {
        TgEfFilterEntity? entity = null;
        try
        {
            if (dto is null)
                return;

            // Try to find existing entity
            entity = await GetQuery(isReadOnly: false).SingleOrDefaultAsync(x => x.Uid == dto.Uid, ct);
            if (entity is null && dto.FilterType != TgEnumFilterType.Custom)
                // Find by FilterType and Name
                entity = await GetQuery(isReadOnly: false).SingleOrDefaultAsync(x => x.FilterType == dto.FilterType && x.Name == dto.Name, ct);

            if (entity is null)
            {
                if (EfContext is DbContext dbContext)
                    dbContext.ChangeTracker.Clear();
                // Create new entity
                entity = TgEfDomainUtils.CreateNewEntity(dto, isUidCopy: true);
                EfContext.Filters.Add(entity);
            }
            else
            {
                // Update existing entity
                TgEfDomainUtils.FillEntity(dto, entity, isUidCopy: false);
            }

            ValidateAndNormalize(entity);
            await EfContext.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            TgLogUtils.WriteException(ex, "Error saving filter");
            throw;
        }
        finally
        {
            // Avoid EF tracking issues
            if (entity is not null)
                EfContext.DetachItem(entity);
        }
    }

    /// <inheritdoc />
    public async Task SaveListAsync(IEnumerable<TgEfFilterDto> dtos, CancellationToken ct = default)
    {
        try
        {
            foreach (var dto in dtos)
            {
                await SaveAsync(dto, ct);
            }
        }
        catch (Exception ex)
        {
            TgLogUtils.WriteException(ex, "Error saving filters");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task ApplyStandardRulesAsync(IReadOnlyCollection<TgEfFilterDto> dtos, Guid legacyExtensionsUid, CancellationToken ct = default)
    {
        await using var transaction = await EfContext.Database.BeginTransactionAsync(ct);
        var existing = await EfContext.Filters.ToListAsync(ct);
        var legacy = existing.Find(rule => rule.Uid == legacyExtensionsUid && rule.FilterType == TgEnumFilterType.AllowedExtensions);
        if (legacy is not null)
            EfContext.Filters.Remove(legacy);

        var maximum = dtos.Single(dto => dto.FilterType == TgEnumFilterType.MaxSize);
        var currentMaximum = existing.Find(rule => rule.Uid == maximum.Uid);
        if (currentMaximum is { FilterType: TgEnumFilterType.MaxSize, Size: 100, SizeType: TgEnumFileSizeType.MBytes })
        {
            currentMaximum.Name = maximum.Name;
            currentMaximum.Size = maximum.Size;
            currentMaximum.SizeType = maximum.SizeType;
        }

        var additions = dtos.Where(dto => !existing.Any(rule => rule.Uid == dto.Uid ||
            (rule.FilterType == dto.FilterType && rule.Name == dto.Name))).ToList();
        foreach (var dto in additions)
        {
            var entity = TgEfDomainUtils.CreateNewEntity(dto, isUidCopy: true);
            if (legacy is not null && entity.FilterType is TgEnumFilterType.MediaCategory or TgEnumFilterType.BlockAnimations)
                entity.IsEnabled = legacy.IsEnabled;
            ValidateAndNormalize(entity);
            EfContext.Filters.Add(entity);
        }
        await EfContext.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    /// <inheritdoc />
    public async Task SetEnabledAsync(Guid uid, bool isEnabled, CancellationToken ct = default)
    {
        var updated = await EfContext.Filters.Where(filter => filter.Uid == uid)
            .ExecuteUpdateAsync(setters => setters.SetProperty(filter => filter.IsEnabled, isEnabled), ct);
        if (updated == 0)
            throw new DbUpdateConcurrencyException("Фильтр больше не существует в хранилище");
    }

    #endregion
}
