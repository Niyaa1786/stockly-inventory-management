using Stockly.Domain.Exceptions;

namespace Stockly.Domain.Entities;

public class Stock
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Product? Product { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Warehouse? Warehouse { get; private set; }
    public decimal Quantity { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    private Stock() { }

    public Stock(Guid productId, Guid warehouseId)
    {
        if (productId == Guid.Empty)
            throw new DomainException("Product is required.");

        if (warehouseId == Guid.Empty)
            throw new DomainException("Warehouse is required.");

        Id = Guid.NewGuid();
        ProductId = productId;
        WarehouseId = warehouseId;
        Quantity = 0;
        UpdatedAt = DateTime.UtcNow;
    }

    // Checks
    public bool CanApply(decimal change) => Quantity + change >= 0;
    public bool IsLowStock => Product != null && Product.IsLowStock(Quantity);
    public decimal Shortage => Product?.GetShortage(Quantity) ?? 0;

    // Behaviours
    public void Apply(decimal change)
    {
        if (!CanApply(change))
            throw new DomainException($"Stock cannot become negative. Current: {Quantity}, change: {change}.");

        Quantity += change;
        UpdatedAt = DateTime.UtcNow;
    }
}