using System;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Log for all inventory changes
    /// </summary>
    public class StockMovement
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public Guid WarehouseId { get; set; }

        public Guid ProductId { get; set; }

        public Guid BatchId { get; set; }

        public StockMovementTypeEnum MovementType { get; set; }

        public decimal Quantity { get; set; }

        public decimal NewBalance { get; set; }

        public Guid ReferenceId { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public Warehouse? Warehouse { get; set; }
        public Product? Product { get; set; }
        public Batch? Batch { get; set; }
    }
}
