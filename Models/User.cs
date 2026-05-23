using System;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// System user account table
    /// </summary>
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? StoreId { get; set; }

        public string? Email { get; set; }

        public string? PasswordHash { get; set; }

        public RoleEnum Role { get; set; }

        public AccountStatusEnum Status { get; set; }

        public string? FullName { get; set; }

        public string? PhoneNumber { get; set; }

        public string? AvatarUrl { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}