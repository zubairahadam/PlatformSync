using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlatformSync.Helpers;
using PlatformSync.Services;

namespace PlatformSync.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlatformWellController : ControllerBase
{
    private readonly PlatformWellService _platformWellService;
    public PlatformWellController(PlatformWellService platformWellService)
    {
        _platformWellService = platformWellService;
    }

    [HttpGet("platform")]
    public async Task<IActionResult> GetPlatform()
    {
        try
        {
            var result = await _platformWellService.GetPlatformWellActualAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            return ExceptionHelper.Handle(ex);
        }
    }

    [HttpGet("dummy")]
    public async Task<IActionResult> GetDummy()
    {
        try
        {
            var result = await _platformWellService.GetPlatformWellDummyAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            return ExceptionHelper.Handle(ex);
        }
    }
}