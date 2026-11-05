namespace Stockly.Domain.Entities;

public class StockMovementDetail
{
    public Guid Id { get; private set; }
    public Guid StockMovementId { get; private set; }
    public Guid ProductId { get; private set; }
    public Product? Product { get; private set; }
    public decimal Quantity { get; private set; }

    private StockMovementDetail() { }

    internal StockMovementDetail(Guid stockMovementId, Product product, decimal quantity)
    {
        Id = Guid.NewGuid();
        StockMovementId = stockMovementId;
        ProductId = product.Id;
        Product = product;
        Quantity = quantity;
    }
}
