using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stockly.Api.Responses;
using Stockly.Application.Features.Stocks.GetLowStock;
using Stockly.Application.Features.Stocks.GetProductMovements;
using Stockly.Application.Features.Stocks.GetProductStock;
using Stockly.Application.Features.Stocks.GetStocks;

namespace Stockly.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class StocksController(
    GetStocksUseCase getStocksUseCase,
    GetLowStockUseCase getLowStockUseCase,
    GetProductStockUseCase getProductStockUseCase,
    GetProductMovementsUseCase getProductMovementsUseCase) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<GetStocksResponse>>> GetStocks([FromQuery] GetStocksRequest request, CancellationToken ct)
    {
        var result = await getStocksUseCase.ExecuteAsync(request, ct);
        return Ok(ApiResponse<GetStocksResponse>.Success(result));
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<ApiResponse<GetLowStockResponse>>> GetLowStock([FromQuery] GetLowStockRequest request, CancellationToken ct)
    {
        var result = await getLowStockUseCase.ExecuteAsync(request, ct);
        return Ok(ApiResponse<GetLowStockResponse>.Success(result));
    }

    // "~/" makes the route absolute, so these two live under /api/products/{id}/... while the
    // use cases stay in the Stocks module.
    [HttpGet("~/api/products/{id:guid}/stock")]
    public async Task<ActionResult<ApiResponse<GetProductStockResponse>>> GetProductStock(Guid id, CancellationToken ct)
    {
        var result = await getProductStockUseCase.ExecuteAsync(new GetProductStockRequest { Id = id }, ct);
        return Ok(ApiResponse<GetProductStockResponse>.Success(result));
    }

    [HttpGet("~/api/products/{id:guid}/movements")]
    public async Task<ActionResult<ApiResponse<GetProductMovementsResponse>>> GetProductMovements(Guid id, [FromQuery] GetProductMovementsRequest request, CancellationToken ct)
    {
        request.Id = id;
        var result = await getProductMovementsUseCase.ExecuteAsync(request, ct);
        return Ok(ApiResponse<GetProductMovementsResponse>.Success(result));
    }
}
