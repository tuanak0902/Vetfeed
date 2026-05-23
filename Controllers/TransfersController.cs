using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Services.IServices;
using Vetfeed.Helpers;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransfersController : ControllerBase
{
    private readonly ITransferService _transferService;

    public TransfersController(ITransferService transferService)
    {
        _transferService = transferService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<WarehouseTransferDto>>> CreateTransfer(CreateWarehouseTransferDto createDto)
    {

        var response = await _transferService.CreateTransferAsync(createDto);
        if (!response.Success)
        {
            return BadRequest(response);
        }
        return Ok(response);
    }
}
