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
        var response = await _salesInvoiceService.CreateInvoiceAsync(createDto);
        if (!response.Success)
        {
            return BadRequest(response);
        }
        return Ok(response);
    }
}
