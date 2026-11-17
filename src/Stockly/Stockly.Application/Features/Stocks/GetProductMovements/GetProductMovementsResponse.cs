using Stockly.Domain.Enums;

namespace Stockly.Application.Features.Stocks.GetProductMovements;

public class GetProductMovementsResponse
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public List<ProductMovementDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class ProductMovementDto
{
    public Guid MovementId { get; set; }
    public string Code { get; set; } = string.Empty;
    public StockMovementType Type { get; set; }
    public StockMovementStatus Status { get; set; }
    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public decimal StockChange { get; set; }
    public string? Note { get; set; }
    public Guid CreatedBy { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
