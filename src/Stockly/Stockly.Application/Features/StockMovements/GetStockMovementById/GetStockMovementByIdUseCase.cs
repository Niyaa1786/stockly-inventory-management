using Stockly.Application.Common.Exceptions;
using Stockly.Application.Common.Interfaces;
using Stockly.Domain.Entities;

namespace Stockly.Application.Features.StockMovements.GetStockMovementById;

public class GetStockMovementByIdUseCase(IUnitOfWork unitOfWork)
    : IUseCase<GetStockMovementByIdRequest, GetStockMovementByIdResponse>
{
    public async Task<GetStockMovementByIdResponse> ExecuteAsync(GetStockMovementByIdRequest request, CancellationToken ct = default)
    {
        var movement = await unitOfWork.StockMovements.GetByIdWithDetailsAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockMovement), request.Id);

        return new GetStockMovementByIdResponse
        {
            Id = movement.Id,
            Code = movement.Code,
            Type = movement.Type,
            Status = movement.Status,
            WarehouseId = movement.WarehouseId,
            WarehouseCode = movement.Warehouse?.Code ?? string.Empty,
            WarehouseName = movement.Warehouse?.Name ?? string.Empty,
            SupplierId = movement.SupplierId,
            SupplierName = movement.Supplier?.Name,
            Note = movement.Note,
            CreatedBy = movement.CreatedBy,
            CreatedByName = movement.CreatedByUser?.FullName ?? string.Empty,
            CreatedAt = movement.CreatedAt,
            Details = movement.Details
                .OrderBy(d => d.Product?.Sku)
                .Select(d => new StockMovementDetailDto
                {
                    Id = d.Id,
                    ProductId = d.ProductId,
                    Sku = d.Product?.Sku ?? string.Empty,
                    ProductName = d.Product?.Name ?? string.Empty,
                    Unit = d.Product?.Unit ?? string.Empty,
                    Quantity = d.Quantity
                }).ToList()
        };
    }
}
