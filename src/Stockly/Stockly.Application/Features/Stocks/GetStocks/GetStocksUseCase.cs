using FluentValidation;
using Stockly.Application.Common.Interfaces;

namespace Stockly.Application.Features.Stocks.GetStocks;

public class GetStocksUseCase(IUnitOfWork unitOfWork, IValidator<GetStocksRequest> validator)
    : IUseCase<GetStocksRequest, GetStocksResponse>
{
    public async Task<GetStocksResponse> ExecuteAsync(GetStocksRequest request, CancellationToken ct = default)
    {
        validator.ValidateAndThrow(request);

        var items = await unitOfWork.Stocks.GetPagedWithDetailsAsync(
            request.WarehouseId, request.ProductId, request.CategoryId, request.Keyword,
            lowStockOnly: false, request.IncludeInactive, request.Page, request.PageSize, ct);
        var total = await unitOfWork.Stocks.CountAsync(
            request.WarehouseId, request.ProductId, request.CategoryId, request.Keyword,
            lowStockOnly: false, request.IncludeInactive, ct);

        return new GetStocksResponse
        {
            Items = items.Select(s => new StockItemDto
            {
                Id = s.Id,
                ProductId = s.ProductId,
                ProductSku = s.Product?.Sku ?? string.Empty,
                ProductName = s.Product?.Name ?? string.Empty,
                Unit = s.Product?.Unit ?? string.Empty,
                CategoryId = s.Product?.CategoryId ?? Guid.Empty,
                CategoryName = s.Product?.Category?.Name ?? string.Empty,
                WarehouseId = s.WarehouseId,
                WarehouseCode = s.Warehouse?.Code ?? string.Empty,
                WarehouseName = s.Warehouse?.Name ?? string.Empty,
                Quantity = s.Quantity,
                MinStockLevel = s.Product?.MinStockLevel ?? 0,
                IsLowStock = s.IsLowStock,
                Shortage = s.Shortage,
                UpdatedAt = s.UpdatedAt
            }).ToList(),
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
