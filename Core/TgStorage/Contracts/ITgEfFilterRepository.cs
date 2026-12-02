namespace TgStorage.Contracts;

public interface ITgEfFilterRepository : ITgEfRepository<TgEfFilterEntity, TgEfFilterDto>, IDisposable
{
    /// <summary> Save filter </summary>
    public Task SaveAsync(TgEfFilterDto dto, CancellationToken ct = default);
    /// <summary> Save filter list </summary>
    public Task SaveListAsync(IEnumerable<TgEfFilterDto> dtos, CancellationToken ct = default);
    /// <summary> Добавляет стандартные правила и обновляет предыдущий набор одной транзакцией </summary>
    public Task ApplyStandardRulesAsync(IReadOnlyCollection<TgEfFilterDto> dtos, Guid legacyExtensionsUid, CancellationToken ct = default);
    /// <summary> Сохраняет состояние фильтра по его идентификатору </summary>
    public Task SetEnabledAsync(Guid uid, bool isEnabled, CancellationToken ct = default);
}
