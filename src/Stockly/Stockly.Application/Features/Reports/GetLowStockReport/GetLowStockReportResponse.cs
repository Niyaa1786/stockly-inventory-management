namespace Stockly.Application.Features.Reports.GetLowStockReport;

public class GetLowStockReportResponse
{
    public DateTime GeneratedAt { get; set; }

    // Warehouses that have at least one low-stock line.
    public List<StockGroupSummaryDto> ByWarehouse { get; set; } = new();

    // Sorted by Shortage, largest first.
    public List<StockItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

// Warehouses that have at least one low-stock line.
public class StockGroupSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public int LowStockCount { get; set; }
}

public class StockItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid WarehouseId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public int MinStockLevel { get; set; }
    public bool IsLowStock { get; set; }
    public decimal Shortage { get; set; }
    public DateTime UpdatedAt { get; set; }
}
