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

    public void Add(Stock entity) => context.Stocks.Add(entity);
    public void Update(Stock entity) => context.Stocks.Update(entity);
    public void Remove(Stock entity) => context.Stocks.Remove(entity);
}
