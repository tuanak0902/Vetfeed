using Vetfeed.DTOs;

namespace Vetfeed.Services.IServices;

public interface IProductService
{
    Task<PaginatedList<ProductDto>> GetProductsAsync(ProductFilterDto filter);
    Task<ProductDto?> GetProductByIdAsync(Guid id);
    Task<ProductDto> CreateProductAsync(ProductCreateDto dto);
    Task UpdateProductAsync(Guid id, ProductUpdateDto dto);
    Task DeleteProductAsync(Guid id);
}
