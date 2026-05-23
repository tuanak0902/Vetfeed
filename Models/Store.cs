using System;
using System.Collections.Generic;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Store management table
    /// </summary>
    public class Store
    {
        public Guid Id { get; set; }

        public string StoreCode { get; set; } = null!;

        public string StoreName { get; set; } = null!;

        public string? Address { get; set; }

        public string? PhoneNumber { get; set; }

        public StoreStatusEnum Status { get; set; } = StoreStatusEnum.ACTIVE;

        public DateTime CreatedAt { get; set; }

        // Navigation
        public ICollection<User>? Users { get; set; }
    }
}