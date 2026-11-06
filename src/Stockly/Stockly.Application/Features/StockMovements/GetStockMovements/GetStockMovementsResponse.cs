using Stockly.Domain.Enums;

namespace Stockly.Application.Features.StockMovements.GetStockMovements;

public class GetStockMovementsResponse
{
    public List<StockMovementDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class StockMovementDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public StockMovementType Type { get; set; }
    public StockMovementStatus Status { get; set; }
    public Guid WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public Guid? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public string? Note { get; set; }
    public Guid CreatedBy { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int DetailCount { get; set; }
}
