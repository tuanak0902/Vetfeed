using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Helpers;
using Vetfeed.Services.IServices;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login(LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (result == null)
            return Unauthorized(ApiResponse<LoginResponseDto>.FailureResult("Invalid email or password."));

        return Ok(ApiResponse<LoginResponseDto>.SuccessResult(result, "Login successful."));
    }

    [AllowAnonymous]
    [HttpPost("signup")]
    public async Task<ActionResult<ApiResponse<SignUpResponseDto>>> SignUp(SignUpRequestDto dto)
    {
        try
        {
            var result = await _authService.SignUpAsync(dto);
            return Ok(ApiResponse<SignUpResponseDto>.SuccessResult(result, "Store and manager account created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<SignUpResponseDto>.FailureResult(ex.Message));
        }
    }

    [Authorize(Roles = "MANAGER")]
    [HttpPost("staff")]
    public async Task<ActionResult<ApiResponse<AuthUserDto>>> CreateStaff(CreateStaffRequestDto dto)
    {
        try
        {
            var result = await _authService.CreateStaffAsync(dto);
            return Ok(ApiResponse<AuthUserDto>.SuccessResult(result, "Staff account created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<AuthUserDto>.FailureResult(ex.Message));
        }
    }
}
