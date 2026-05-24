using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Vetfeed.Data;
using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Models;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;

namespace Vetfeed.Services;

public class AuthService : IAuthService
{
    private readonly VetFeedDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IStoreProvider _storeProvider;

    public AuthService(
        VetFeedDbContext context,
        IConfiguration configuration,
        IPasswordHasher<User> passwordHasher,
        IStoreProvider storeProvider)
    {
        _context = context;
        _configuration = configuration;
        _passwordHasher = passwordHasher;
        _storeProvider = storeProvider;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Email != null && x.Email.ToLower() == email);

        if (user == null || user.PasswordHash == null || user.Status != AccountStatusEnum.ACTIVE)
            return null;

        var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (passwordResult == PasswordVerificationResult.Failed)
            return null;

        if (user.Role != RoleEnum.ADMIN && user.StoreId == null)
            throw new InvalidOperationException("Store user must be assigned to a store.");

        var expiresAt = DateTime.UtcNow.AddMinutes(GetExpiryMinutes());
        var token = GenerateToken(user, expiresAt);

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = new AuthUserDto
            {
                Id = user.Id,
                StoreId = user.StoreId,
                Email = user.Email!,
                FullName = user.FullName,
                Role = user.Role
            }
        };
    }

    public async Task<SignUpResponseDto> SignUpAsync(SignUpRequestDto dto)
    {
        var email = NormalizeEmail(dto.Email);
        await EnsureEmailAvailableAsync(email);

        var storeCode = await BuildUniqueStoreCodeAsync(dto.StoreCode, dto.StoreName);
        var now = DateTime.UtcNow;

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var store = new Store
        {
            Id = Guid.NewGuid(),
            StoreCode = storeCode,
            StoreName = dto.StoreName.Trim(),
            Address = NormalizeOptional(dto.StoreAddress),
            PhoneNumber = NormalizeOptional(dto.StorePhoneNumber),
            Status = StoreStatusEnum.ACTIVE,
            CreatedAt = now
        };

        var manager = new User
        {
            Id = Guid.NewGuid(),
            StoreId = store.Id,
            Email = email,
            FullName = dto.FullName.Trim(),
            PhoneNumber = NormalizeOptional(dto.PhoneNumber),
            Role = RoleEnum.MANAGER,
            Status = AccountStatusEnum.ACTIVE,
            CreatedAt = now
        };
        manager.PasswordHash = _passwordHasher.HashPassword(manager, dto.Password);

        await _context.Stores.AddAsync(store);
        await _context.Users.AddAsync(manager);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new SignUpResponseDto
        {
            StoreId = store.Id,
            StoreCode = store.StoreCode,
            StoreName = store.StoreName,
            Auth = BuildLoginResponse(manager)
        };
    }

    public async Task<AuthUserDto> CreateStaffAsync(CreateStaffRequestDto dto)
    {
        var email = NormalizeEmail(dto.Email);
        await EnsureEmailAvailableAsync(email);

        var storeId = _storeProvider.StoreId
            ?? throw new UnauthorizedAccessException("Manager account must be linked to a store.");

        var staff = new User
        {
            Id = Guid.NewGuid(),
            StoreId = storeId,
            Email = email,
            FullName = dto.FullName.Trim(),
            PhoneNumber = NormalizeOptional(dto.PhoneNumber),
            Role = RoleEnum.STAFF,
            Status = AccountStatusEnum.ACTIVE,
            CreatedAt = DateTime.UtcNow
        };
        staff.PasswordHash = _passwordHasher.HashPassword(staff, dto.Password);

        await _context.Users.AddAsync(staff);
        await _context.SaveChangesAsync();

        return MapUser(staff);
    }

    private string GenerateToken(User user, DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        if (user.StoreId.HasValue)
            claims.Add(new Claim("storeId", user.StoreId.Value.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetRequiredJwtValue("Key")));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: GetRequiredJwtValue("Issuer"),
            audience: GetRequiredJwtValue("Audience"),
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private LoginResponseDto BuildLoginResponse(User user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(GetExpiryMinutes());

        return new LoginResponseDto
        {
            Token = GenerateToken(user, expiresAt),
            ExpiresAt = expiresAt,
            User = MapUser(user)
        };
    }

    private AuthUserDto MapUser(User user)
    {
        return new AuthUserDto
        {
            Id = user.Id,
            StoreId = user.StoreId,
            Email = user.Email!,
            FullName = user.FullName,
            Role = user.Role
        };
    }

    private async Task EnsureEmailAvailableAsync(string email)
    {
        var emailExists = await _context.Users
            .IgnoreQueryFilters()
            .AnyAsync(x => x.Email != null && x.Email.ToLower() == email);

        if (emailExists)
            throw new InvalidOperationException("Email is already registered.");
    }

    private async Task<string> BuildUniqueStoreCodeAsync(string? requestedCode, string storeName)
    {
        var baseCode = !string.IsNullOrWhiteSpace(requestedCode)
            ? NormalizeCode(requestedCode)
            : NormalizeCode(storeName);

        if (string.IsNullOrWhiteSpace(baseCode))
            baseCode = "STORE";

        var code = baseCode;
        while (await _context.Stores.AnyAsync(x => x.StoreCode == code))
        {
            code = $"{baseCode}-{Random.Shared.Next(1000, 9999)}";
        }

        return code;
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string NormalizeCode(string value)
    {
        var chars = value
            .Trim()
            .ToUpperInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-')
            .ToArray();

        return string.Join("-", new string(chars)
            .Split('-', StringSplitOptions.RemoveEmptyEntries));
    }

    private int GetExpiryMinutes()
    {
        return _configuration.GetValue<int?>("Jwt:ExpireMinutes") ?? 480;
    }

    private string GetRequiredJwtValue(string key)
    {
        return _configuration[$"Jwt:{key}"]
            ?? throw new InvalidOperationException($"Jwt:{key} is not configured.");
    }
}
