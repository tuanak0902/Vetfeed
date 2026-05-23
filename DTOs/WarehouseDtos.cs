using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class WarehouseDto
{
    public Guid Id { get; set; }
    public string? WarehouseCode { get; set; }
    public string? WarehouseName { get; set; }
    public string? Address { get; set; }
    public WarehouseStatusEnum Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class WarehouseCreateDto
{
    [Required(ErrorMessage = "Warehouse code is required")]
    public string WarehouseCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Warehouse name is required")]
    public string WarehouseName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    public string Address { get; set; } = string.Empty;

    public WarehouseStatusEnum Status { get; set; } = WarehouseStatusEnum.ACTIVE;
    public string? Notes { get; set; }
}

public class WarehouseUpdateDto : WarehouseCreateDto
{
}

public class WarehouseFilterDto
{
    public string? Keyword { get; set; }
    public WarehouseStatusEnum? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
}
