using FluentValidation;

namespace Stockly.Application.Features.StockMovements.CreateStockMovement;

public class CreateStockMovementValidator : AbstractValidator<CreateStockMovementRequest>
{
    public CreateStockMovementValidator()
    {
        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Type must be In, Out or Adjustment.");

        RuleFor(x => x.WarehouseId)
            .NotEmpty().WithMessage("Warehouse is required.");

        RuleFor(x => x.SupplierId)
            .NotEqual(Guid.Empty).WithMessage("Supplier is invalid.")
            .When(x => x.SupplierId.HasValue);

        RuleFor(x => x.Note)
            .MaximumLength(500).WithMessage("Note must not exceed 500 characters.");

        RuleFor(x => x.Details)
            .NotEmpty().WithMessage("At least one detail is required.");

        RuleForEach(x => x.Details).ChildRules(detail =>
        {
            detail.RuleFor(d => d.ProductId)
                .NotEmpty().WithMessage("Product is required.");

            detail.RuleFor(d => d.Quantity)
                .NotEqual(0).WithMessage("Quantity must not be 0.")
                .PrecisionScale(18, 3, true).WithMessage("Quantity must have at most 3 decimal places.");
        });
    }
}
