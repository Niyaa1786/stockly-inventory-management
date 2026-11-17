namespace Stockly.Application.Features.Stocks.GetProductStock;

public class GetProductStockResponse
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int MinStockLevel { get; set; }
    public bool IsActive { get; set; }
    public decimal TotalQuantity { get; set; }
    public List<WarehouseStockDto> Warehouses { get; set; } = new();
}

public class WarehouseStockDto
{
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public bool WarehouseIsActive { get; set; }
    public decimal Quantity { get; set; }
    public bool IsLowStock { get; set; }
    public DateTime UpdatedAt { get; set; }
}
