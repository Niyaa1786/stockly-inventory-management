using FluentValidation;
using Stockly.Application.Common.Interfaces;

namespace Stockly.Application.Features.Reports.GetLowStockReport;

public class GetLowStockReportUseCase(IUnitOfWork unitOfWork, IValidator<GetLowStockReportRequest> validator)
    : IUseCase<GetLowStockReportRequest, GetLowStockReportResponse>
{
    public async Task<GetLowStockReportResponse> ExecuteAsync(GetLowStockReportRequest request, CancellationToken ct = default)
    {
        validator.ValidateAndThrow(request);

        var stocks = (await unitOfWork.Stocks.GetAllWithDetailsAsync(
            request.WarehouseId, request.CategoryId, request.Keyword,
            lowStockOnly: true, includeInactive: false, ct)).ToList();

        var byWarehouse = stocks
            .GroupBy(s => new { s.WarehouseId, Name = s.Warehouse?.Name ?? string.Empty })
            .OrderBy(g => g.Key.Name)
            .Select(g => new StockGroupSummaryDto
            {
                Id = g.Key.WarehouseId,
                Name = g.Key.Name,
                ProductCount = g.Select(s => s.ProductId).Distinct().Count(),
                LowStockCount = g.Count(s => s.IsLowStock)
            }).ToList();

        var pageItems = stocks
            .OrderByDescending(s => s.Shortage)
            .ThenBy(s => s.Product?.Sku)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(s => new StockItemDto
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
            }).ToList();

        return new GetLowStockReportResponse
        {
            GeneratedAt = DateTime.UtcNow,
            ByWarehouse = byWarehouse,
            Items = pageItems,
            TotalCount = stocks.Count,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
