using HabitManager.Models;
using HabitManager.Shared.Helpers;
using System.Net.Http.Json;

namespace HabitManager.Shared.Services;

public abstract class BaseAuthService : IAuthService  // saģenerēja MI
{
    private readonly HttpClient _httpClient;

    protected BaseAuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task RegisterAsync(string username, string password)
    {
        var request = new RegisterDto(
            Username: username,
            Password: password
        );

        var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);

        if (!response.IsSuccessStatusCode)
        {
            var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
            throw new InvalidOperationException(errorMsg);
        }

        var raw = await response.Content.ReadAsStringAsync();  // ņemam tokenu no veiksmīgas servera atbildes
        var token = raw.Trim('"');

        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("Empty token received from server.");

        await SaveTokenAsync(token);
    }

    public async Task LoginAsync(string username, string password)
    {
        var request = new LoginDto(
            Username: username,
            Password: password
        );

        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

        if (!response.IsSuccessStatusCode)
        {
            var errorMsg = await HttpResponseErrorHelper.ReadErrorMessageAsync(response);
            throw new InvalidOperationException(errorMsg);
        }

        var raw = await response.Content.ReadAsStringAsync();
        var token = raw.Trim('"');

        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("Empty token received from server.");

        await SaveTokenAsync(token);
    }

    public Task LogoutAsync() => ClearTokenAsync();

    public abstract Task<string?> GetTokenAsync();

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrWhiteSpace(token);
    }

    // Iekšējās realizācijas detaļas:
    protected abstract Task SaveTokenAsync(string token);
    protected abstract Task ClearTokenAsync();
}