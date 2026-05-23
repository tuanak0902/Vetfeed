using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Product master table
    /// </summary>
    public class Product
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public string? ProductCode { get; set; }

        public string? ProductName { get; set; }

        public ProductTypeEnum ProductType { get; set; }

        public string? BaseUnit { get; set; }

        public string? ProductImage { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        public ProductStatusEnum Status { get; set; } = ProductStatusEnum.ACTIVE;

        // Navigation
        public ICollection<SupplierProduct>? SupplierProducts { get; set; }
        public ICollection<Price>? Prices { get; set; }
        public ICollection<Batch>? Batches { get; set; }
        public ICollection<UnitConversion> UnitConversions { get; set; } = new List<UnitConversion>();
        public ICollection<StockMovement>? StockMovements { get; set; }
    }
}