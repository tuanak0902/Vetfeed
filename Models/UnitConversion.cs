using System;
using System.ComponentModel.DataAnnotations;

namespace Vetfeed.Models
{
    /// <summary>
    /// Unit conversion for products
    /// </summary>
    public class UnitConversion
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ProductId { get; set; }

        public string ImportUnit { get; set; } = string.Empty;

        public decimal ConversionRate { get; set; }

        // Navigation
        public Product? Product { get; set; }
    }
}