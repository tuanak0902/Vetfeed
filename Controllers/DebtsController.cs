using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Helpers;
using Vetfeed.Services.IServices;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DebtsController : ControllerBase
{
    private readonly IDebtService _debtService;

    public DebtsController(IDebtService debtService)
    {
        _debtService = debtService;
    }

    /// <summary>
    /// Paginated list of customers/suppliers with a non-zero debt balance.
    /// Used for the debt list screen.
    /// </summary>
    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<PaginatedList<DebtSummaryDto>>>> GetSummary(
        [FromQuery] EntityTypeEnum? entityType,
        [FromQuery] string? keyword,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        var filter = new DebtFilterDto
        {
            EntityType = entityType,
            Keyword = keyword,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await _debtService.GetDebtSummaryAsync(filter);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Full debt detail + transaction history for a single customer or supplier.
    /// Used for the detail modal.
    /// </summary>
    [HttpGet("detail/{entityType}/{entityId:guid}")]
    public async Task<ActionResult<ApiResponse<DebtDetailDto>>> GetDetail(
        EntityTypeEnum entityType,
        Guid entityId)
    {
        var result = await _debtService.GetDebtDetailAsync(entityType, entityId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Record a manual debt payment (reduces balance for a customer or supplier).
    /// </summary>
    [HttpPost("payment")]
    public async Task<ActionResult<ApiResponse<object>>> RecordPayment(
        [FromBody] RecordDebtPaymentDto dto)
    {
        var result = await _debtService.RecordPaymentAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
