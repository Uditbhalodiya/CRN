using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public AuthController(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] LoginDto registerDto)
    {
        var result = await _identityService.RegisterAsync(registerDto);
        if (!result)
        {
            return BadRequest(new { message = "Username already exists." });
        }

        return Ok(new { message = "User registered successfully." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var tokenDto = await _identityService.LoginAsync(loginDto);
        if (tokenDto == null)
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        return Ok(tokenDto);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto refreshRequestDto)
    {
        var tokenDto = await _identityService.RefreshTokenAsync(refreshRequestDto);
        if (tokenDto == null)
        {
            return BadRequest(new { message = "Invalid refresh token or token expired." });
        }

        return Ok(tokenDto);
    }
}
