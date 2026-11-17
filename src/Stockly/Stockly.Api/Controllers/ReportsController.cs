using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stockly.Api.Responses;
using Stockly.Application.Features.Reports.GetInventoryReport;
using Stockly.Application.Features.Reports.GetLowStockReport;
using Stockly.Domain.Enums;

namespace Stockly.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = nameof(Role.Admin))]
public class ReportsController(
    GetInventoryReportUseCase getInventoryReportUseCase,
    GetLowStockReportUseCase getLowStockReportUseCase) : ControllerBase
{
    [HttpGet("inventory")]
    public async Task<ActionResult<ApiResponse<GetInventoryReportResponse>>> GetInventoryReport([FromQuery] GetInventoryReportRequest request, CancellationToken ct)
    {
        var result = await getInventoryReportUseCase.ExecuteAsync(request, ct);
        return Ok(ApiResponse<GetInventoryReportResponse>.Success(result));
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<ApiResponse<GetLowStockReportResponse>>> GetLowStockReport([FromQuery] GetLowStockReportRequest request, CancellationToken ct)
    {
        var result = await getLowStockReportUseCase.ExecuteAsync(request, ct);
        return Ok(ApiResponse<GetLowStockReportResponse>.Success(result));
    }
}
