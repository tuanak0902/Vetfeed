using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Helpers;
using Vetfeed.Services.IServices;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedList<CustomerDto>>>> GetCustomers([FromQuery] CustomerFilterDto filter)
    {
        var result = await _customerService.GetCustomersAsync(filter);
        return Ok(ApiResponse<PaginatedList<CustomerDto>>.SuccessResult(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetCustomer(Guid id)
    {
        var result = await _customerService.GetCustomerByIdAsync(id);
        if (result == null) return NotFound(ApiResponse.FailureResult("Customer not found."));
        return Ok(ApiResponse<CustomerDto>.SuccessResult(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> CreateCustomer(CustomerCreateDto dto)
    {
        var result = await _customerService.CreateCustomerAsync(dto);
        return CreatedAtAction(nameof(GetCustomer), new { id = result.Id }, ApiResponse<CustomerDto>.SuccessResult(result, "Customer created successfully."));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateCustomer(Guid id, CustomerUpdateDto dto)
    {
        await _customerService.UpdateCustomerAsync(id, dto);
        return Ok(ApiResponse.SuccessResult("Customer updated successfully."));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCustomer(Guid id)
    {
        await _customerService.DeleteCustomerAsync(id);
        return Ok(ApiResponse.SuccessResult("Customer deleted successfully."));
    }
}
