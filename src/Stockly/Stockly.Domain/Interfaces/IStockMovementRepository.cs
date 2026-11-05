using Stockly.Domain.Entities;
using Stockly.Domain.Enums;

namespace Stockly.Domain.Interfaces
{
    public interface IStockMovementRepository : IBaseRepository<StockMovement, Guid>
    {
        Task<StockMovement?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
        Task<StockMovement?> GetByIdForUpdateWithDetailsAsync(Guid id, CancellationToken ct = default);
        Task<int> CountByCodePrefixAsync(string codePrefix, CancellationToken ct = default);
        Task<int> CountAsync(string? keyword, Guid? warehouseId, StockMovementType? type, StockMovementStatus? status, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default);
        Task<IEnumerable<StockMovement>> GetPagedWithDetailsAsync(string? keyword, Guid? warehouseId, StockMovementType? type, StockMovementStatus? status, DateTime? fromDate, DateTime? toDate, int page, int pageSize, CancellationToken ct = default);
    }
}