using Stockly.Domain.Enums;

namespace Stockly.Application.Features.Stocks.GetProductMovements;

public class GetProductMovementsRequest
{
    public Guid Id { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public Guid? WarehouseId { get; set; }
    public StockMovementType? Type { get; set; }
    public StockMovementStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
