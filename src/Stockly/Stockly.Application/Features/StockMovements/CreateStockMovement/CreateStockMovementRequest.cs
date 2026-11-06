using System.Text.Json.Serialization;
using Stockly.Domain.Enums;

namespace Stockly.Application.Features.StockMovements.CreateStockMovement;

public class CreateStockMovementRequest
{
    public StockMovementType Type { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? SupplierId { get; set; }
    public string? Note { get; set; }
    public List<CreateStockMovementDetailRequest> Details { get; set; } = new();

    [JsonIgnore]
    public Guid UserId { get; set; }
}

public class CreateStockMovementDetailRequest
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
}
