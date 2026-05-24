using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Services.IServices;
using Vetfeed.Helpers;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesInvoicesController : ControllerBase
{
    private readonly ISalesInvoiceService _salesInvoiceService;

    public SalesInvoicesController(ISalesInvoiceService salesInvoiceService)
    {
        _salesInvoiceService = salesInvoiceService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<SalesInvoiceDto>>> CreateInvoice(CreateSalesInvoiceDto createDto)
    {
        try
        {
            var created = await _salesInvoiceService.CreateInvoiceAsync(createDto);
            return Ok(ApiResponse<SalesInvoiceDto>.SuccessResult(created, "Sales invoice created successfully."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<SalesInvoiceDto>.FailureResult(ex.Message));
        }
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedList<SalesInvoiceDto>>>> Get([FromQuery] SalesInvoiceFilterDto filter)
    {
        try
        {
            var paged = await _salesInvoiceService.GetInvoicesAsync(filter);
            return Ok(ApiResponse<PaginatedList<SalesInvoiceDto>>.SuccessResult(paged, "Sales invoices retrieved."));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<PaginatedList<SalesInvoiceDto>>.FailureResult(ex.Message));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<SalesInvoiceDto>>> GetById(Guid id)
    {
        try
        {
            var dto = await _salesInvoiceService.GetByIdAsync(id);
            if (dto == null)
                return NotFound(ApiResponse<SalesInvoiceDto>.FailureResult("Sales invoice not found."));
            return Ok(ApiResponse<SalesInvoiceDto>.SuccessResult(dto));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse<SalesInvoiceDto>.FailureResult(ex.Message));
        }
    }
}
