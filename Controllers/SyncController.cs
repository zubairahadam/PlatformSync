using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlatformSync.Helpers;
using PlatformSync.Services;

namespace PlatformSync.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncController : ControllerBase
{
    private readonly SyncService _syncService;

    public SyncController(SyncService syncService)
    {
        _syncService = syncService;
    }

    [HttpPost("actual")]
    public async Task<IActionResult> Sync()
    {

        try
        {
            await _syncService.SyncAsync();

            return Ok("Sync Completed");
        }
        catch (Exception ex)
        {
            return ExceptionHelper.Handle(ex);
        }
    }

    [HttpPost("dummy")]
    public async Task<IActionResult> SyncDummy()
    {
        try
        {
            await _syncService.SyncDummyAsync();

            return Ok("Dummy Sync Completed");
        }
        catch (Exception ex)
        {
            return ExceptionHelper.Handle(ex);
        }
    }
}