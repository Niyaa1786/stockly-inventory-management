using System.Globalization;
using Stockly.Domain.Enums;
using Stockly.Domain.Exceptions;

namespace Stockly.Domain.Entities;

public class StockMovement
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public StockMovementType Type { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Warehouse? Warehouse { get; private set; }
    public Guid? SupplierId { get; private set; }
    public Supplier? Supplier { get; private set; }
    public string? Note { get; private set; }
    public Guid CreatedBy { get; private set; }
    public User? CreatedByUser { get; private set; }
    public StockMovementStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<StockMovementDetail> _details = new();
    public IReadOnlyCollection<StockMovementDetail> Details => _details.AsReadOnly();

    private StockMovement() { }

    public StockMovement(
        string code,
        StockMovementType type,
        Warehouse warehouse,
        Supplier? supplier,
        string? note,
        Guid createdBy)
    {
        ValidateRules(code, type, warehouse, supplier, note, createdBy);

        Id = Guid.NewGuid();
        Code = code.Trim();
        Type = type;
        WarehouseId = warehouse.Id;
        SupplierId = supplier?.Id;
        Note = note?.Trim();
        CreatedBy = createdBy;
        Status = StockMovementStatus.Completed;
        CreatedAt = DateTime.UtcNow;
    }

    // Checks
    public bool CanBeCancelled => Status == StockMovementStatus.Completed;
    public bool HasDetails => _details.Count > 0;

    public decimal GetStockChange(StockMovementDetail detail)
        => Type == StockMovementType.Out ? -detail.Quantity : detail.Quantity;

    public decimal GetReversalChange(StockMovementDetail detail) => -GetStockChange(detail);

    // Behaviours
    public void AddDetail(Product product, decimal quantity)
    {
        if (!product.CanBeUsedInStockMovement)
            throw new DomainException($"Product '{product.Sku}' is deactivated and cannot be used for stock movements.");

        if (_details.Any(d => d.ProductId == product.Id))
            throw new DomainException("A product can appear only once in a stock movement.");

        if (Type == StockMovementType.Adjustment)
        {
            if (quantity == 0)
                throw new DomainException($"Quantity of product '{product.Sku}' must not be 0.");
        }
        else if (quantity <= 0)
        {
            throw new DomainException($"Quantity of product '{product.Sku}' must be greater than 0.");
        }

        _details.Add(new StockMovementDetail(Id, product, quantity));
    }

    public void EnsureHasDetails()
    {
        if (!HasDetails)
            throw new DomainException("A stock movement must have at least one detail.");
    }

    public void Cancel()
    {
        if (!CanBeCancelled)
            throw new DomainException("Only a completed stock movement can be cancelled.");

        Status = StockMovementStatus.Cancelled;
    }

    public static string GetCodePrefix(StockMovementType type, DateTime utcNow)
    {
        string typePrefix;

        if (type == StockMovementType.In)
            typePrefix = "PNK";
        else if (type == StockMovementType.Out)
            typePrefix = "PXK";
        else if (type == StockMovementType.Adjustment)
            typePrefix = "PDC";
        else
            throw new DomainException("Stock movement type is invalid.");

        return $"{typePrefix}-{utcNow.ToString("yyyyMMdd")}-";
    }

    public static string BuildCode(string prefix, int sequence)
        => $"{prefix}{sequence.ToString("D3")}";

    private static void ValidateRules(
        string code,
        StockMovementType type,
        Warehouse warehouse,
        Supplier? supplier,
        string? note,
        Guid createdBy)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Stock movement code is required.");

        if (!Enum.IsDefined(type))
            throw new DomainException("Stock movement type is invalid.");

        if (createdBy == Guid.Empty)
            throw new DomainException("Creator is required.");

        if (!warehouse.CanBeUsedInStockMovement)
            throw new DomainException($"Warehouse '{warehouse.Code}' is deactivated and cannot be used for stock movements.");

        if (supplier != null)
        {
            if (type != StockMovementType.In)
                throw new DomainException("A supplier can only be set on a stock-in movement.");

            if (!supplier.CanBeUsedInStockMovement)
                throw new DomainException($"Supplier '{supplier.Name}' is deactivated and cannot be used for stock movements.");
        }

        if (type == StockMovementType.Adjustment && string.IsNullOrWhiteSpace(note))
            throw new DomainException("A note is required for an adjustment.");
    }
}
