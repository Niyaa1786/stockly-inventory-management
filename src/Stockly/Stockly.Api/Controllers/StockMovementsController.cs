using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stockly.Api.Responses;
using Stockly.Application.Features.StockMovements.CancelStockMovement;
using Stockly.Application.Features.StockMovements.CreateStockMovement;
using Stockly.Application.Features.StockMovements.GetStockMovementById;
using Stockly.Application.Features.StockMovements.GetStockMovements;
using Stockly.Domain.Enums;

namespace Stockly.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class StockMovementsController(
    GetStockMovementsUseCase getStockMovementsUseCase,
    GetStockMovementByIdUseCase getStockMovementByIdUseCase,
    CreateStockMovementUseCase createStockMovementUseCase,
    CancelStockMovementUseCase cancelStockMovementUseCase) : ControllerBase
{
    private const string WriteRoles = $"{nameof(Role.Admin)},{nameof(Role.WarehouseStaff)}";

    [HttpGet]
    public async Task<ActionResult<ApiResponse<GetStockMovementsResponse>>> GetStockMovements([FromQuery] GetStockMovementsRequest request, CancellationToken ct)
    {
        var result = await getStockMovementsUseCase.ExecuteAsync(request, ct);
        return Ok(ApiResponse<GetStockMovementsResponse>.Success(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<GetStockMovementByIdResponse>>> GetStockMovementById(Guid id, CancellationToken ct)
    {
        var result = await getStockMovementByIdUseCase.ExecuteAsync(new GetStockMovementByIdRequest { Id = id }, ct);
        return Ok(ApiResponse<GetStockMovementByIdResponse>.Success(result));
    }

    [HttpPost]
    [Authorize(Roles = WriteRoles)]
    public async Task<ActionResult<ApiResponse<CreateStockMovementResponse>>> CreateStockMovement(CreateStockMovementRequest request, CancellationToken ct)
    {
        request.UserId = GetUserId();
        var result = await createStockMovementUseCase.ExecuteAsync(request, ct);
        return Ok(ApiResponse<CreateStockMovementResponse>.Success(result, "Stock movement created successfully."));
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = WriteRoles)]
    public async Task<ActionResult<ApiResponse<CancelStockMovementResponse>>> CancelStockMovement(Guid id, CancellationToken ct)
    {
        var result = await cancelStockMovementUseCase.ExecuteAsync(new CancelStockMovementRequest { Id = id }, ct);
        return Ok(ApiResponse<CancelStockMovementResponse>.Success(result, "Stock movement cancelled successfully."));
    }

    private Guid GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            throw new UnauthorizedAccessException("User ID claim not found");
        return Guid.Parse(userId);
    }
}
