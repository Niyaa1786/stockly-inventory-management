using Microsoft.EntityFrameworkCore;
using Stockly.Domain.Entities;
using Stockly.Domain.Enums;
using Stockly.Domain.Interfaces;
using Stockly.Infrastructure.Persistence.Data;

namespace Stockly.Infrastructure.Persistence.Repositories;

public class StockMovementRepository(AppDbContext context) : IStockMovementRepository
{
    public async Task<StockMovement?> GetByIdAsync(Guid id, CancellationToken ct)
        => await context.StockMovements.FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<StockMovement?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
        => await context.StockMovements
            .AsNoTracking()
            .AsSplitQuery()
            .Include(m => m.Warehouse)
            .Include(m => m.Supplier)
            .Include(m => m.CreatedByUser)
            .Include(m => m.Details).ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<StockMovement?> GetByIdForUpdateWithDetailsAsync(Guid id, CancellationToken ct = default)
        => await context.StockMovements
            .Include(m => m.Details).ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<int> CountByCodePrefixAsync(string codePrefix, CancellationToken ct = default)
        => await context.StockMovements.CountAsync(m => m.Code.StartsWith(codePrefix), ct);

    public async Task<int> CountAsync(string? keyword, Guid? warehouseId, StockMovementType? type, StockMovementStatus? status, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var query = context.StockMovements.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(m => m.Code.Contains(keyword));

        if (warehouseId.HasValue)
            query = query.Where(m => m.WarehouseId == warehouseId);

        if (type.HasValue)
            query = query.Where(m => m.Type == type);

        if (status.HasValue)
            query = query.Where(m => m.Status == status);

        if (fromDate.HasValue)
        {
            var from = fromDate.Value.Date;
            query = query.Where(m => m.CreatedAt >= from);
        }

        if (toDate.HasValue)
        {
            var toExclusive = toDate.Value.Date.AddDays(1);
            query = query.Where(m => m.CreatedAt < toExclusive);
        }

        return await query.CountAsync(ct);
    }

    public async Task<IEnumerable<StockMovement>> GetPagedWithDetailsAsync(string? keyword, Guid? warehouseId, StockMovementType? type, StockMovementStatus? status, DateTime? fromDate, DateTime? toDate, int page, int pageSize, CancellationToken ct = default)
    {
        var query = context.StockMovements
            .AsNoTracking()
            .Include(m => m.Warehouse)
            .Include(m => m.Supplier)
            .Include(m => m.CreatedByUser)
            .Include(m => m.Details)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(m => m.Code.Contains(keyword));

        if (warehouseId.HasValue)
            query = query.Where(m => m.WarehouseId == warehouseId.Value);

        if (type.HasValue)
            query = query.Where(m => m.Type == type.Value);

        if (status.HasValue)
            query = query.Where(m => m.Status == status.Value);

        if (fromDate.HasValue)
        {
            var from = fromDate.Value.Date;
            query = query.Where(m => m.CreatedAt >= from);
        }

        if (toDate.HasValue)
        {
            var toExclusive = toDate.Value.Date.AddDays(1);
            query = query.Where(m => m.CreatedAt < toExclusive);
        }

        return await query
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Code)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public void Add(StockMovement entity) => context.StockMovements.Add(entity);
    public void Update(StockMovement entity) => context.StockMovements.Update(entity);
    public void Remove(StockMovement entity) => context.StockMovements.Remove(entity);
}