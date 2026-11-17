using FluentValidation;

namespace Stockly.Application.Features.Stocks.GetProductMovements;

public class GetProductMovementsValidator : AbstractValidator<GetProductMovementsRequest>
{
    public GetProductMovementsValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Type must be In, Out or Adjustment.")
            .When(x => x.Type.HasValue);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status must be Completed or Cancelled.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate!.Value).WithMessage("To date must not be before from date.")
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue);
    }
}
