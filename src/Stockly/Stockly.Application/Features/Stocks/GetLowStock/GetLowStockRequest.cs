namespace Stockly.Application.Features.Stocks.GetLowStock;

public class GetLowStockRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Keyword { get; set; }
    public Guid? WarehouseId { get; set; }
    public Guid? CategoryId { get; set; }
}
