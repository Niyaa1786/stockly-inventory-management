using Stockly.Domain.Enums;

namespace Stockly.Domain.Interfaces
{
    public record StockMovementFilter(
        string? Keyword,
        Guid? WarehouseId,
        StockMovementType? Type,
        StockMovementStatus? Status,
        DateTime? FromDate,
        DateTime? ToDate);
}
