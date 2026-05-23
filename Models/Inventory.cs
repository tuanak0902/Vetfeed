using System;
using System.ComponentModel.DataAnnotations;

namespace Vetfeed.Models
{
    /// <summary>
    /// Inventory management by warehouse and batch
    /// </summary>
    public class Inventory
    {
        [Key]
        public Guid Id { get; set; }

        public Guid WarehouseId { get; set; }
        public Guid BatchId { get; set; }

        public decimal BaseQuantity { get; set; }
        public decimal AverageCostPrice { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Navigation
        public Warehouse? Warehouse { get; set; }
        public Batch? Batch { get; set; }
    }
}