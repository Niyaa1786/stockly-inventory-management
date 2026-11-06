using FluentValidation;
using Stockly.Application.Common.Exceptions;
using Stockly.Application.Common.Interfaces;
using Stockly.Domain.Entities;
using Stockly.Domain.Exceptions;

namespace Stockly.Application.Features.StockMovements.CreateStockMovement;

public class CreateStockMovementUseCase(IUnitOfWork unitOfWork, IValidator<CreateStockMovementRequest> validator)
    : IUseCase<CreateStockMovementRequest, CreateStockMovementResponse>
{
    public async Task<CreateStockMovementResponse> ExecuteAsync(CreateStockMovementRequest request, CancellationToken ct = default)
    {
        validator.ValidateAndThrow(request);

        var warehouse = await unitOfWork.Warehouses.GetByIdAsync(request.WarehouseId, ct)
            ?? throw new NotFoundException(nameof(Warehouse), request.WarehouseId);

        Supplier? supplier = null;
        if (request.SupplierId.HasValue)
        {
            supplier = await unitOfWork.Suppliers.GetByIdAsync(request.SupplierId.Value, ct)
                ?? throw new NotFoundException(nameof(Supplier), request.SupplierId.Value);
        }

        var productIds = request.Details.Select(d => d.ProductId).Distinct().ToList();
        var products = (await unitOfWork.Products.GetByIdsAsync(productIds, ct)).ToDictionary(p => p.Id);

        var codePrefix = StockMovement.GetCodePrefix(request.Type, DateTime.UtcNow);
        var sequence = await unitOfWork.StockMovements.CountByCodePrefixAsync(codePrefix, ct) + 1;
        var code = StockMovement.BuildCode(codePrefix, sequence);

        var movement = new StockMovement(code, request.Type, warehouse, supplier, request.Note, request.UserId);

        foreach (var detail in request.Details)
        {
            if (!products.TryGetValue(detail.ProductId, out var product))
                throw new NotFoundException(nameof(Product), detail.ProductId);

            movement.AddDetail(product, detail.Quantity);
        }

        movement.EnsureHasDetails();

        var stocks = (await unitOfWork.Stocks.GetByWarehouseAndProductsAsync(movement.WarehouseId, productIds, ct)).ToDictionary(s => s.ProductId);

        foreach (var detail in movement.Details)
        {
            if (!stocks.TryGetValue(detail.ProductId, out var stock))
            {
                stock = new Stock(detail.ProductId, movement.WarehouseId);
                unitOfWork.Stocks.Add(stock);
                stocks[detail.ProductId] = stock;
            }

            var change = movement.GetStockChange(detail);

            stock.Apply(change);
        }

        unitOfWork.StockMovements.Add(movement);
        await unitOfWork.SaveChangesAsync(ct);

        return new CreateStockMovementResponse
        {
            Id = movement.Id,
            Code = movement.Code,
            Type = movement.Type,
            Status = movement.Status,
            WarehouseId = movement.WarehouseId,
            SupplierId = movement.SupplierId,
            Note = movement.Note,
            CreatedBy = movement.CreatedBy,
            CreatedAt = movement.CreatedAt,
            Details = movement.Details.Select(d => new CreateStockMovementDetailResponse
            {
                ProductId = d.ProductId,
                Quantity = d.Quantity
            }).ToList()
        };
    }
}