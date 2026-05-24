using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;
namespace Vetfeed.Models
{
    /// <summary>
    /// Warehouse transfer receipt between warehouses
    /// </summary>
    public class WarehouseTransfer
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public string? TransferCode { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime TransferDate { get; set; }

        public Guid FromWarehouseId { get; set; }

        public Guid ToWarehouseId { get; set; }

        public string? Notes { get; set; }
        public WarehouseTransferStatusEnum Status { get; set; }

        // Navigation
        public Warehouse? FromWarehouse { get; set; }
        public Warehouse? ToWarehouse { get; set; }
        public ICollection<WarehouseTransferItem>? WarehouseTransferItems { get; set; }
    }
}