using FluentValidation;
using Stockly.Application.Common.Exceptions;
using Stockly.Application.Common.Interfaces;
using Stockly.Domain.Entities;

namespace Stockly.Application.Features.Stocks.GetProductMovements;

public class GetProductMovementsUseCase(IUnitOfWork unitOfWork, IValidator<GetProductMovementsRequest> validator)
    : IUseCase<GetProductMovementsRequest, GetProductMovementsResponse>
{
    public async Task<GetProductMovementsResponse> ExecuteAsync(GetProductMovementsRequest request, CancellationToken ct = default)
    {
        validator.ValidateAndThrow(request);

        var product = await unitOfWork.Products.GetByIdWithDetailsAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        var items = await unitOfWork.StockMovements.GetPagedByProductWithDetailsAsync(
            request.Id, request.WarehouseId, request.Type, request.Status, request.FromDate, request.ToDate,
            request.Page, request.PageSize, ct);
        var total = await unitOfWork.StockMovements.CountByProductAsync(
            request.Id, request.WarehouseId, request.Type, request.Status, request.FromDate, request.ToDate, ct);

        return new GetProductMovementsResponse
        {
            ProductId = product.Id,
            Sku = product.Sku,
            ProductName = product.Name,
            Unit = product.Unit,
            Items = items.Select(m => new ProductMovementDto
            {
                MovementId = m.Id,
                Code = m.Code,
                Type = m.Type,
                Status = m.Status,
                WarehouseId = m.WarehouseId,
                WarehouseName = m.Warehouse?.Name ?? string.Empty,
                StockChange = m.GetStockChange(m.Details.Single(d => d.ProductId == request.Id)),
                Note = m.Note,
                CreatedBy = m.CreatedBy,
                CreatedByName = m.CreatedByUser?.FullName ?? string.Empty,
                CreatedAt = m.CreatedAt
            }).ToList(),
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
