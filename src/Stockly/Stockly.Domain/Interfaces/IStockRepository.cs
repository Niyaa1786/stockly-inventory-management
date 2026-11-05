using Stockly.Domain.Entities;

namespace Stockly.Domain.Interfaces
{
    public interface IStockRepository : IBaseRepository<Stock, Guid>
    {
        // Tracked: callers change the returned rows through Stock.Apply.
        Task<IEnumerable<Stock>> GetByWarehouseAndProductsAsync(Guid warehouseId, IReadOnlyCollection<Guid> productIds, CancellationToken ct = default);
    }
}
