using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Enums;
using Vetfeed.StoreContext;
using Vetfeed.Services.IServices;

namespace Vetfeed.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoreProvider _storeProvider;

    public ProductService(IUnitOfWork unitOfWork, IStoreProvider storeProvider)
    {
        _unitOfWork = unitOfWork;
        _storeProvider = storeProvider;
    }

    public async Task<PaginatedList<ProductDto>> GetProductsAsync(ProductFilterDto filter)
    {
        var pagedProducts = await _unitOfWork.Products.GetPagedAsync(filter);
        
        return new PaginatedList<ProductDto>
        {
            Items = pagedProducts.Items.Select(MapToDto),
            TotalCount = pagedProducts.TotalCount,
            PageNumber = pagedProducts.PageNumber,
            PageSize = pagedProducts.PageSize
        };
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id)
    {
        var product = await _unitOfWork.Products.GetWithDetailsAsync(id);
        return product == null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateProductAsync(ProductCreateDto dto)
    {
        if (await _unitOfWork.Products.ExistsByCodeAsync(dto.ProductCode))
            throw new Exception("Product code already exists.");

        if (await _unitOfWork.Products.ExistsByNameAsync(dto.ProductName))
            throw new Exception("Product name already exists.");

        var storeId = _storeProvider.StoreId ?? Guid.Empty;

        var product = new Product
        {
            Id = Guid.NewGuid(),
            StoreId = storeId,
            ProductCode = dto.ProductCode,
            ProductName = dto.ProductName,
            ProductType = dto.ProductType,
            BaseUnit = dto.BaseUnit,
            ProductImage = dto.ProductImage,
            Notes = dto.Notes,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow
        };

        // Add Initial Price
        var price = new Price
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            SalePrice = dto.SalePrice,
            EffectiveFrom = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        // Add Unit Conversions
        var conversions = dto.UnitConversions.Select(u => new UnitConversion
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            ImportUnit = u.ImportUnit,
            ConversionRate = u.ConversionRate
        }).ToList();

        // Validation for conversions
        foreach (var conv in conversions)
        {
            if (conv.ImportUnit == product.BaseUnit)
                throw new Exception($"Conversion unit '{conv.ImportUnit}' cannot be the same as base unit.");
        }

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.Prices.AddAsync(price);
            foreach (var conv in conversions)
            {
                await _unitOfWork.UnitConversions.AddAsync(conv);
            }

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }

        // Fetch back with details for the return DTO
        return MapToDto(await _unitOfWork.Products.GetWithDetailsAsync(product.Id) ?? product);
    }

    public async Task UpdateProductAsync(Guid id, ProductUpdateDto dto)
    {
        var product = await _unitOfWork.Products.GetWithDetailsAsync(id);
        if (product == null) throw new Exception("Product not found.");

        if (await _unitOfWork.Products.ExistsByCodeAsync(dto.ProductCode, id))
            throw new Exception("Product code already exists.");

        if (await _unitOfWork.Products.ExistsByNameAsync(dto.ProductName, id))
            throw new Exception("Product name already exists.");

        product.ProductCode = dto.ProductCode;
        product.ProductName = dto.ProductName;
        product.ProductType = dto.ProductType;
        product.BaseUnit = dto.BaseUnit;
        product.ProductImage = dto.ProductImage;
        product.Notes = dto.Notes;
        product.Status = dto.Status;

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            // Handle Price Update
            var currentPrice = await _unitOfWork.Prices.GetActivePriceAsync(id);
            if (currentPrice == null || currentPrice.SalePrice != dto.SalePrice)
            {
                if (currentPrice != null)
                {
                    currentPrice.EffectiveTo = DateTime.UtcNow;
                    _unitOfWork.Prices.Update(currentPrice);
                }

                var newPrice = new Price
                {
                    Id = Guid.NewGuid(),
                    ProductId = id,
                    SalePrice = dto.SalePrice,
                    EffectiveFrom = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.Prices.AddAsync(newPrice);
            }

            // Handle Unit Conversion Sync
            var existingConversions = await _unitOfWork.UnitConversions.GetByProductAsync(id);
            _unitOfWork.UnitConversions.DeleteRange(existingConversions);

            foreach (var u in dto.UnitConversions)
            {
                if (u.ImportUnit == product.BaseUnit)
                    throw new Exception($"Conversion unit '{u.ImportUnit}' cannot be the same as base unit.");

                await _unitOfWork.UnitConversions.AddAsync(new UnitConversion
                {
                    Id = Guid.NewGuid(),
                    ProductId = id,
                    ImportUnit = u.ImportUnit,
                    ConversionRate = u.ConversionRate
                });
            }

            _unitOfWork.Products.Update(product);
            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task DeleteProductAsync(Guid id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) throw new Exception("Product not found.");

        if (await _unitOfWork.Products.HasDependenciesAsync(id))
            throw new Exception("Cannot delete product as it is referenced in transactions or inventory.");

        product.Status = ProductStatusEnum.DELETED;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.CompleteAsync();
    }

    private ProductDto MapToDto(Product product)
    {
        var currentPrice = product.Prices?
            .Where(pr => pr.EffectiveFrom <= DateTime.UtcNow && (pr.EffectiveTo == null || pr.EffectiveTo > DateTime.UtcNow))
            .OrderByDescending(pr => pr.EffectiveFrom)
            .FirstOrDefault();

        return new ProductDto
        {
            Id = product.Id,
            ProductCode = product.ProductCode,
            ProductName = product.ProductName,
            ProductType = product.ProductType,
            BaseUnit = product.BaseUnit,
            ProductImage = product.ProductImage,
            Notes = product.Notes,
            CreatedAt = product.CreatedAt,
            Status = product.Status,
            CurrentPrice = currentPrice?.SalePrice,
            UnitConversions = product.UnitConversions?.Select(u => new UnitConversionDto
            {
                ImportUnit = u.ImportUnit,
                ConversionRate = u.ConversionRate
            }).ToList() ?? new List<UnitConversionDto>()
        };
    }
}
