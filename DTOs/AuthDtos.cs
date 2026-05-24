using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class LoginRequestDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}

public class SignUpRequestDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = null!;

    [Required]
    public string FullName { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? StoreCode { get; set; }

    [Required]
    public string StoreName { get; set; } = null!;

    public string? StoreAddress { get; set; }

    public string? StorePhoneNumber { get; set; }
}

public class CreateStaffRequestDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = null!;

    [Required]
    public string FullName { get; set; } = null!;

    public string? PhoneNumber { get; set; }
}

public class AuthUserDto
{
    public Guid Id { get; set; }
    public Guid? StoreId { get; set; }
    public string Email { get; set; } = null!;
    public string? FullName { get; set; }
    public RoleEnum Role { get; set; }
}

public class LoginResponseDto
{
    public string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public AuthUserDto User { get; set; } = null!;
}

public class SignUpResponseDto
{
    public Guid StoreId { get; set; }
    public string StoreCode { get; set; } = null!;
    public string StoreName { get; set; } = null!;
    public LoginResponseDto Auth { get; set; } = null!;
}
