using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public string? ProductCode { get; set; }
    public string? ProductName { get; set; }
    public ProductTypeEnum ProductType { get; set; }
    public string? BaseUnit { get; set; }
    public string? ProductImage { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public ProductStatusEnum Status { get; set; }
    public decimal? CurrentPrice { get; set; }
    public List<UnitConversionDto> UnitConversions { get; set; } = new();
}

public class UnitConversionDto
{
    [Required]
    public string ImportUnit { get; set; } = string.Empty;
    [Range(0.0001, double.MaxValue, ErrorMessage = "Conversion rate must be greater than 0")]
    public decimal ConversionRate { get; set; }
}

public class ProductCreateDto
{
    [Required(ErrorMessage = "Product code is required")]
    public string ProductCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Product name is required")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    public ProductTypeEnum ProductType { get; set; } = ProductTypeEnum.FOOD;

    [Required(ErrorMessage = "Base unit is required")]
    public string BaseUnit { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Sale price must be positive")]
    public decimal SalePrice { get; set; }

    public string? ProductImage { get; set; }
    public string? Notes { get; set; }
    public ProductStatusEnum Status { get; set; } = ProductStatusEnum.ACTIVE;

    public List<UnitConversionDto> UnitConversions { get; set; } = new();
}

public class ProductUpdateDto : ProductCreateDto
{
    // NewSalePrice is inherited from SalePrice. 
    // In service, we will compare with current price to decide if we create a new entry.
}

public class ProductFilterDto
{
    public string? Keyword { get; set; }
    public ProductStatusEnum? Status { get; set; }
    public ProductTypeEnum? ProductType { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
}
