using Microsoft.AspNetCore.Mvc;
using PlatformSync.DTOs;

namespace PlatformSync.Helpers;

public static class ExceptionHelper
{
    public static IActionResult Handle(Exception ex)
    {
        return ex switch
        {
            UnauthorizedAccessException =>
                new UnauthorizedObjectResult(
                    new ErrorDto
                    {
                        Message = ex.Message
                    }),

            _ =>
                new ObjectResult(
                    new ErrorDto
                    {
                        Message = ex.Message
                    })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                }
        };
    }
}