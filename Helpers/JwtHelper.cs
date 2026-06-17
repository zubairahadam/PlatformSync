using PlatformSync.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;

namespace PlatformSync.Helpers;

public class JwtHelper
{
    public static bool IsTokenValid(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return false;

        var handler = new JwtSecurityTokenHandler();

        if (!handler.CanReadToken(token))
            return false;

        var jwtToken = handler.ReadJwtToken(token);
        var expiryDateUnix = long.Parse(jwtToken.Claims.First(x => x.Type == "exp").Value);

        var expiryDateTimeUtc = DateTimeOffset.FromUnixTimeSeconds(expiryDateUnix).UtcDateTime;

        return expiryDateTimeUtc > DateTime.UtcNow;
    }
}
