using Microsoft.EntityFrameworkCore;
using Stockly.Domain.Entities;
using Stockly.Domain.Interfaces;
using Stockly.Infrastructure.Persistence.Data;

namespace Stockly.Infrastructure.Persistence.Repositories;

public class StockRepository(AppDbContext context) : IStockRepository
{
    public async Task<Stock?> GetByIdAsync(Guid id, CancellationToken ct)
        => await context.Stocks.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IEnumerable<Stock>> GetByWarehouseAndProductsAsync(Guid warehouseId, IReadOnlyCollection<Guid> productIds, CancellationToken ct = default)
        => await context.Stocks
            .Where(s => s.WarehouseId == warehouseId && productIds.Contains(s.ProductId))
            .ToListAsync(ct);

    public async Task<IEnumerable<Stock>> GetByProductWithDetailsAsync(Guid productId, CancellationToken ct = default)
        => await context.Stocks
            .AsNoTracking()
            .Include(s => s.Product)
            .Include(s => s.Warehouse)
            .Where(s => s.ProductId == productId)
            .OrderBy(s => s.Warehouse!.Name)
            .ToListAsync(ct);

    public async Task<int> CountAsync(Guid? warehouseId, Guid? productId, Guid? categoryId, string? keyword, bool lowStockOnly, bool includeInactive, CancellationToken ct = default)
    {
        var query = context.Stocks.AsQueryable();

        if (!includeInactive)
            query = query.Where(s => s.Product!.IsActive && s.Warehouse!.IsActive);

        if (warehouseId.HasValue)
            query = query.Where(s => s.WarehouseId == warehouseId.Value);

        if (productId.HasValue)
            query = query.Where(s => s.ProductId == productId.Value);

        if (categoryId.HasValue)
            query = query.Where(s => s.Product!.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(s => s.Product!.Name.Contains(keyword) || s.Product!.Sku.Contains(keyword));

        if (lowStockOnly)
            query = query.Where(s => s.Quantity <= s.Product!.MinStockLevel);

        return await query.CountAsync(ct);
    }

    public async Task<IEnumerable<Stock>> GetPagedWithDetailsAsync(Guid? warehouseId, Guid? productId, Guid? categoryId, string? keyword, bool lowStockOnly, bool includeInactive, int page, int pageSize, CancellationToken ct = default)
    {
        var query = context.Stocks
            .AsNoTracking()
            .Include(s => s.Product).ThenInclude(p => p!.Category)
            .Include(s => s.Warehouse)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(s => s.Product!.IsActive && s.Warehouse!.IsActive);

        if (warehouseId.HasValue)
            query = query.Where(s => s.WarehouseId == warehouseId.Value);

        if (productId.HasValue)
            query = query.Where(s => s.ProductId == productId.Value);

        if (categoryId.HasValue)
            query = query.Where(s => s.Product!.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(s => s.Product!.Name.Contains(keyword) || s.Product!.Sku.Contains(keyword));

        if (lowStockOnly)
            query = query.Where(s => s.Quantity <= s.Product!.MinStockLevel);

        var ordered = lowStockOnly
            ? query.OrderByDescending(s => s.Product!.MinStockLevel - s.Quantity)
            : query.OrderBy(s => s.Warehouse!.Name);

        return await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Stock>> GetAllWithDetailsAsync(Guid? warehouseId, Guid? categoryId, string? keyword, bool lowStockOnly, bool includeInactive, CancellationToken ct = default)
    {
        var query = context.Stocks
            .AsNoTracking()
            .Include(s => s.Product).ThenInclude(p => p!.Category)
            .Include(s => s.Warehouse)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(s => s.Product!.IsActive && s.Warehouse!.IsActive);

        if (warehouseId.HasValue)
            query = query.Where(s => s.WarehouseId == warehouseId.Value);

        if (categoryId.HasValue)
            query = query.Where(s => s.Product!.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(s => s.Product!.Name.Contains(keyword) || s.Product!.Sku.Contains(keyword));

        if (lowStockOnly)
            query = query.Where(s => s.Quantity <= s.Product!.MinStockLevel);

        return await query
            .OrderBy(s => s.Warehouse!.Name)
            .ToListAsync(ct);
    }

    public void Add(Stock entity) => context.Stocks.Add(entity);
    public void Update(Stock entity) => context.Stocks.Update(entity);
    public void Remove(Stock entity) => context.Stocks.Remove(entity);
}
