using Stockly.Domain.Enums;

namespace Stockly.Application.Features.StockMovements.CreateStockMovement;

public class CreateStockMovementResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public StockMovementType Type { get; set; }
    public StockMovementStatus Status { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? SupplierId { get; set; }
    public string? Note { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<CreateStockMovementDetailResponse> Details { get; set; } = new();
}

public class CreateStockMovementDetailResponse
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
}
