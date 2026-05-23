using System;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Warehouse transfer item (batch, quantity, status)
    /// </summary>
    public class WarehouseTransferItem
    {
        [Key]
        public Guid Id { get; set; }

        public Guid WarehouseTransferId { get; set; }

        public Guid BatchId { get; set; }

        public decimal TransferQuantity { get; set; }

        public WarehouseTransferItemStatusEnum Status { get; set; }

        public string? Notes { get; set; }

        // Navigation
        public WarehouseTransfer? WarehouseTransfer { get; set; }
        public Batch? Batch { get; set; }
    }
}