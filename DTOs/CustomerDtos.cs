using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public CustomerTypeEnum CustomerType { get; set; }
    public decimal? DebtLimit { get; set; }
    public decimal TotalPurchaseAmount { get; set; }
    public decimal CurrentDebtAmount { get; set; }
    public CustomerStatusEnum Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CustomerCreateDto
{
    [Required(ErrorMessage = "Customer code is required")]
    public string CustomerCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer name is required")]
    public string CustomerName { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Invalid phone number")]
    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    [Required]
    public CustomerTypeEnum CustomerType { get; set; } = CustomerTypeEnum.INDIVIDUAL;

    public decimal? DebtLimit { get; set; }
    public string? Notes { get; set; }
    public CustomerStatusEnum Status { get; set; } = CustomerStatusEnum.ACTIVE;
}

public class CustomerUpdateDto : CustomerCreateDto
{
}

public class CustomerFilterDto
{
    public string? Keyword { get; set; }
    public CustomerStatusEnum? Status { get; set; }
    public CustomerTypeEnum? CustomerType { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
}
