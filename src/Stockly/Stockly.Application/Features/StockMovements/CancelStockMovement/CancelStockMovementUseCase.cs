using Stockly.Application.Common.Exceptions;
using Stockly.Application.Common.Interfaces;
using Stockly.Domain.Entities;
using Stockly.Domain.Exceptions;

namespace Stockly.Application.Features.StockMovements.CancelStockMovement;

public class CancelStockMovementUseCase(IUnitOfWork unitOfWork)
    : IUseCase<CancelStockMovementRequest, CancelStockMovementResponse>
{
    public async Task<CancelStockMovementResponse> ExecuteAsync(CancelStockMovementRequest request, CancellationToken ct = default)
    {
        var movement = await unitOfWork.StockMovements.GetByIdForUpdateWithDetailsAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(StockMovement), request.Id);

        movement.Cancel();

        var productIds = movement.Details.Select(d => d.ProductId).Distinct().ToList();
        var stocks = (await unitOfWork.Stocks.GetByWarehouseAndProductsAsync(movement.WarehouseId, productIds, ct))
            .ToDictionary(s => s.ProductId);

        foreach (var detail in movement.Details)
        {
            if (!stocks.TryGetValue(detail.ProductId, out var stock))
            {
                stock = new Stock(detail.ProductId, movement.WarehouseId);
                unitOfWork.Stocks.Add(stock);
                stocks[detail.ProductId] = stock;
            }

            var change = movement.GetReversalChange(detail);

            stock.Apply(change);
        }

        await unitOfWork.SaveChangesAsync(ct);

        return new CancelStockMovementResponse
        {
            Id = movement.Id,
            Code = movement.Code,
            Status = movement.Status
        };
    }
}