using System;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Supplier - Product mapping
    /// </summary>
    public class SupplierProduct
    {
        [Key]
        public Guid Id { get; set; }

        public Guid SupplierId { get; set; }

        public Guid ProductId { get; set; }

        public decimal? DefaultImportPrice { get; set; }

        public SupplierProductStatusEnum Status { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public Supplier? Supplier { get; set; }
        public Product? Product { get; set; }
    }
}