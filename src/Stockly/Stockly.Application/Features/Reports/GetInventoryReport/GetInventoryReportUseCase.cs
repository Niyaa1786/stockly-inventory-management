using FluentValidation;
using Stockly.Application.Common.Interfaces;

namespace Stockly.Application.Features.Reports.GetInventoryReport;

public class GetInventoryReportUseCase(IUnitOfWork unitOfWork, IValidator<GetInventoryReportRequest> validator)
    : IUseCase<GetInventoryReportRequest, GetInventoryReportResponse>
{
    public async Task<GetInventoryReportResponse> ExecuteAsync(GetInventoryReportRequest request, CancellationToken ct = default)
    {
        validator.ValidateAndThrow(request);

        // One unpaged load: summaries need every row, then the page is cut from the same list.
        var stocks = (await unitOfWork.Stocks.GetAllWithDetailsAsync(
            request.WarehouseId, request.CategoryId, request.Keyword,
            lowStockOnly: false, request.IncludeInactive, ct)).ToList();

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

        var byCategory = stocks
            .GroupBy(s => new
            {
                Id = s.Product?.CategoryId ?? Guid.Empty,
                Name = s.Product?.Category?.Name ?? string.Empty
            })
            .OrderBy(g => g.Key.Name)
            .Select(g => new StockGroupSummaryDto
            {
                Id = g.Key.Id,
                Name = g.Key.Name,
                ProductCount = g.Select(s => s.ProductId).Distinct().Count(),
                LowStockCount = g.Count(s => s.IsLowStock)
            }).ToList();

        var pageItems = stocks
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

        return new GetInventoryReportResponse
        {
            GeneratedAt = DateTime.UtcNow,
            ByWarehouse = byWarehouse,
            ByCategory = byCategory,
            Items = pageItems,
            TotalCount = stocks.Count,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
