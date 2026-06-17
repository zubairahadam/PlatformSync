using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PlatformSync.Helpers;
using PlatformSync.Models;
using PlatformSync.Services;

namespace PlatformSync.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        try
        {
            await _authService.LoginAsync(
                request.Username,
                request.Password);

            return Ok("Login successful");
        }
        catch (Exception ex)
        {
            return ExceptionHelper.Handle(ex);
        }
    }
}