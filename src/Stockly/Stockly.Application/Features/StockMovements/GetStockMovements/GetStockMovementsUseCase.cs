using FluentValidation;
using Stockly.Application.Common.Interfaces;

namespace Stockly.Application.Features.StockMovements.GetStockMovements;

public class GetStockMovementsUseCase(IUnitOfWork unitOfWork, IValidator<GetStockMovementsRequest> validator)
    : IUseCase<GetStockMovementsRequest, GetStockMovementsResponse>
{
    public async Task<GetStockMovementsResponse> ExecuteAsync(GetStockMovementsRequest request, CancellationToken ct = default)
    {
        validator.ValidateAndThrow(request);

        var items = await unitOfWork.StockMovements.GetPagedWithDetailsAsync(
            request.Keyword, request.WarehouseId, request.Type, request.Status, request.FromDate, request.ToDate,
            request.Page, request.PageSize, ct);
        var total = await unitOfWork.StockMovements.CountAsync(
            request.Keyword, request.WarehouseId, request.Type, request.Status, request.FromDate, request.ToDate, ct);

        return new GetStockMovementsResponse
        {
            Items = items.Select(m => new StockMovementDto
            {
                Id = m.Id,
                Code = m.Code,
                Type = m.Type,
                Status = m.Status,
                WarehouseId = m.WarehouseId,
                WarehouseName = m.Warehouse?.Name ?? string.Empty,
                SupplierId = m.SupplierId,
                SupplierName = m.Supplier?.Name,
                Note = m.Note,
                CreatedBy = m.CreatedBy,
                CreatedByName = m.CreatedByUser?.FullName ?? string.Empty,
                CreatedAt = m.CreatedAt,
                DetailCount = m.Details.Count
            }).ToList(),
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
