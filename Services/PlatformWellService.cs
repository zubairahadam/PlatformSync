using Microsoft.Extensions.Options;
using PlatformSync.DTOs;
using PlatformSync.Models;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace PlatformSync.Services;

public class PlatformWellService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public PlatformWellService(HttpClient httpClient, AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    private void SetAuthorizationHeader()
    {
        var token = _authService.GetToken();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<PlatformDto>> GetPlatformWellActualAsync()
    {
        SetAuthorizationHeader();

        var response = await _httpClient.GetAsync("/api/PlatformWell/GetPlatformWellActual");

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException("Token is invalid.");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to retrieve platform data. Status Code: {(int)response.StatusCode}");
        }

        var json = await response.Content.ReadAsStringAsync();

        var res = JsonSerializer.Deserialize<List<PlatformDto>>
        (
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        );

        return res ?? [];
    }

    public async Task<List<PlatformDummyDto>> GetPlatformWellDummyAsync()
    {
        SetAuthorizationHeader();

        var response = await _httpClient.GetAsync("/api/PlatformWell/GetPlatformWellDummy");

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException("Token is invalid.");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to retrieve platform data. Status Code: {(int)response.StatusCode}");
        }

        var json = await response.Content.ReadAsStringAsync();

        var res = JsonSerializer.Deserialize<List<PlatformDummyDto>>
        (
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        );

        return res ?? [];
    }
}