using Stockly.Domain.Enums;

namespace Stockly.Application.Features.StockMovements.CancelStockMovement;

public class CancelStockMovementResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public StockMovementStatus Status { get; set; }
}
