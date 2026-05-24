using Vetfeed.DTOs;

namespace Vetfeed.Services.IServices;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
    Task<SignUpResponseDto> SignUpAsync(SignUpRequestDto dto);
    Task<AuthUserDto> CreateStaffAsync(CreateStaffRequestDto dto);
}
