using Microsoft.AspNetCore.Mvc;
using SmartClinic.BLL.DTOs;
using SmartClinic.BLL.Services;

namespace SmartClinic.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterPatientDto dto)
    {
        try
        {
            var response = await _authService.RegisterPatientAsync(dto);
            return Ok(response);
        }
        catch (InvalidOperationException error)
        {
            return Conflict(new { message = error.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        try
        {
            var response = await _authService.LoginAsync(dto);
            return Ok(response);
        }
        catch (UnauthorizedAccessException error)
        {
            return Unauthorized(new { message = error.Message });
        }
    }
}