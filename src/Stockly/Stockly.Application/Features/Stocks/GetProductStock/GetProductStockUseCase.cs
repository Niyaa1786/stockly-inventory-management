using Stockly.Application.Common.Exceptions;
using Stockly.Application.Common.Interfaces;
using Stockly.Domain.Entities;

namespace Stockly.Application.Features.Stocks.GetProductStock;

public class GetProductStockUseCase(IUnitOfWork unitOfWork)
    : IUseCase<GetProductStockRequest, GetProductStockResponse>
{
    public async Task<GetProductStockResponse> ExecuteAsync(GetProductStockRequest request, CancellationToken ct = default)
    {
        var product = await unitOfWork.Products.GetByIdWithDetailsAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        var stocks = (await unitOfWork.Stocks.GetByProductWithDetailsAsync(request.Id, ct)).ToList();

        return new GetProductStockResponse
        {
            ProductId = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            Unit = product.Unit,
            MinStockLevel = product.MinStockLevel,
            IsActive = product.IsActive,
            TotalQuantity = stocks.Sum(s => s.Quantity),
            Warehouses = stocks.Select(s => new WarehouseStockDto
            {
                WarehouseId = s.WarehouseId,
                WarehouseCode = s.Warehouse?.Code ?? string.Empty,
                WarehouseName = s.Warehouse?.Name ?? string.Empty,
                WarehouseIsActive = s.Warehouse?.IsActive ?? false,
                Quantity = s.Quantity,
                IsLowStock = s.IsLowStock,
                UpdatedAt = s.UpdatedAt
            }).ToList()
        };
    }
}
