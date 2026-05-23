using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Physical warehouse management
    /// </summary>
    public class Warehouse
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public string? WarehouseCode { get; set; }

        public string? WarehouseName { get; set; }

        public string? Address { get; set; }

        public WarehouseStatusEnum Status { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public ICollection<Inventory>? Inventories { get; set; }
        public ICollection<ImportReceipt>? ImportReceipts { get; set; }
        public ICollection<SalesInvoiceItem>? SalesInvoiceItems { get; set; }

        public ICollection<WarehouseTransfer>? WarehouseTransferFroms { get; set; }
        public ICollection<WarehouseTransfer>? WarehouseTransferTos { get; set; }
        public ICollection<StockMovement>? StockMovements { get; set; }
    }
}