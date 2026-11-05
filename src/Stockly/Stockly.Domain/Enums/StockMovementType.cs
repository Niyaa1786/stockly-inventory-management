namespace Stockly.Domain.Enums;

public enum StockMovementType
{
    // Values start at 1 so an omitted "type" in a request (default 0) fails IsInEnum validation
    // instead of silently becoming a stock-in.
    In = 1,
    Out = 2,
    Adjustment = 3
}
