using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Helpers;
using Vetfeed.Services.IServices;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedList<ProductDto>>>> GetProducts([FromQuery] ProductFilterDto filter)
    {
        var result = await _productService.GetProductsAsync(filter);
        return Ok(ApiResponse<PaginatedList<ProductDto>>.SuccessResult(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetProduct(Guid id)
    {
        var result = await _productService.GetProductByIdAsync(id);
        if (result == null) return NotFound(ApiResponse.FailureResult("Product not found."));
        return Ok(ApiResponse<ProductDto>.SuccessResult(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProductDto>>> CreateProduct(ProductCreateDto dto)
    {
        var result = await _productService.CreateProductAsync(dto);
        return CreatedAtAction(nameof(GetProduct), new { id = result.Id }, ApiResponse<ProductDto>.SuccessResult(result, "Product created successfully."));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateProduct(Guid id, ProductUpdateDto dto)
    {
        await _productService.UpdateProductAsync(id, dto);
        return Ok(ApiResponse.SuccessResult("Product updated successfully."));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProduct(Guid id)
    {
        await _productService.DeleteProductAsync(id);
        return Ok(ApiResponse.SuccessResult("Product deleted successfully."));
    }
}
