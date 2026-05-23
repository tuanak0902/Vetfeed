using System;
using System.ComponentModel.DataAnnotations;

namespace Vetfeed.Models
{
    /// <summary>
    /// Product price history by time range
    /// </summary>
    public class Price
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ProductId { get; set; }

        public decimal SalePrice { get; set; }

        public DateTime EffectiveFrom { get; set; }

        public DateTime? EffectiveTo { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public Product? Product { get; set; }
    }
}