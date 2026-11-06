using Stockly.Domain.Enums;

namespace Stockly.Application.Features.StockMovements.GetStockMovements;

public class GetStockMovementsRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Keyword { get; set; }
    public Guid? WarehouseId { get; set; }
    public StockMovementType? Type { get; set; }
    public StockMovementStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
