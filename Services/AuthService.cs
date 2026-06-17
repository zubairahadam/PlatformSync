using PlatformSync.Helpers;
using PlatformSync.Models;
using System.Net.Http.Headers;

namespace PlatformSync.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly TokenStore _token;

    public AuthService(HttpClient httpClient, TokenStore token)
    {
        _httpClient = httpClient;
        _token = token;
    }

    public async Task<string> LoginAsync(string username, string password)
    {
        var request = new LoginRequest
        {
            Username = username,
            Password = password
        };

        var response = await _httpClient.PostAsJsonAsync(
            "/api/Account/Login",
            request);

        if(!response.IsSuccessStatusCode)
        {
            throw new Exception("Invalid username or password");
        }

        var token = (await response.Content.ReadAsStringAsync()).Replace("\"", "");

        _token.Token = token;

        return token;
    }

    public string GetToken()
    {
        if (string.IsNullOrEmpty(_token.Token))
        {
            throw new UnauthorizedAccessException("Please login first");
        }

        if (!JwtHelper.IsTokenValid(_token.Token))
        {
            throw new UnauthorizedAccessException("Token expired. Please login again");
        }

        return _token.Token;
    }
}