using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Services.IServices;
using Vetfeed.Helpers;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReturnsController : ControllerBase
{
    private readonly IReturnService _returnService;

    public ReturnsController(IReturnService returnService)
    {
        _returnService = returnService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ReturnReceiptDto>>> CreateReturn(CreateReturnReceiptDto createDto)
    {

        var response = await _returnService.CreateReturnAsync(createDto);
        if (!response.Success)
        {
            return BadRequest(response);
        }
        return Ok(response);
    }
}
