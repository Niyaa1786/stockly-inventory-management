using Stockly.Domain.Entities;

namespace Stockly.Domain.Interfaces
{
    public interface IStockRepository : IBaseRepository<Stock, Guid>
    {
        Task<IEnumerable<Stock>> GetByWarehouseAndProductsAsync(Guid warehouseId, IReadOnlyCollection<Guid> productIds, CancellationToken ct = default);
        Task<IEnumerable<Stock>> GetByProductWithDetailsAsync(Guid productId, CancellationToken ct = default);
        Task<int> CountAsync(Guid? warehouseId, Guid? productId, Guid? categoryId, string? keyword, bool lowStockOnly, bool includeInactive, CancellationToken ct = default);
        Task<IEnumerable<Stock>> GetPagedWithDetailsAsync(Guid? warehouseId, Guid? productId, Guid? categoryId, string? keyword, bool lowStockOnly, bool includeInactive, int page, int pageSize, CancellationToken ct = default);
        Task<IEnumerable<Stock>> GetAllWithDetailsAsync(Guid? warehouseId, Guid? categoryId, string? keyword, bool lowStockOnly, bool includeInactive, CancellationToken ct = default);
    }
}
