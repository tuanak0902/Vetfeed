using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class WarehouseTransferDto
{
    public Guid Id { get; set; }
    public string TransferCode { get; set; } = null!;
    public Guid FromWarehouseId { get; set; }
    public string FromWarehouseName { get; set; } = null!;
    public Guid ToWarehouseId { get; set; }
    public string ToWarehouseName { get; set; } = null!;
    public DateTime TransferDate { get; set; }
    public string? Notes { get; set; }
    public WarehouseTransferStatusEnum Status { get; set; }
    public List<WarehouseTransferItemDto> Items { get; set; } = new();
}
public class WarehouseTransferFilterDto
{
    public string? Keyword { get; set; }
    public Guid? FromWarehouseId { get; set; }
    public Guid? ToWarehouseId { get; set; }
    public DateTime? TransferDate { get; set; }
    public string? Notes { get; set; }
    public WarehouseTransferStatusEnum? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
}
public class WarehouseTransferItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public Guid BatchId { get; set; }
    public string BatchCode { get; set; } = null!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = null!;
}

public class CreateWarehouseTransferDto
{
    [Required]
    public Guid FromWarehouseId { get; set; }

    [Required]
    public Guid ToWarehouseId { get; set; }

    [Required]
    public DateTime TransferDate { get; set; }

    public string? Notes { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreateWarehouseTransferItemDto> Items { get; set; } = new();
}

public class CreateWarehouseTransferItemDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public Guid BatchId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    [Required]
    public string Unit { get; set; } = null!;
}
