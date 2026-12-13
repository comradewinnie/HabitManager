using HabitManager.Models;
using HabitManager.Shared.Helpers;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Net.Sockets;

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

        try
        {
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
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"RegisterAsync error: {ex.Message}");

            if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                throw new InvalidOperationException("Server unavailable. Please try later.");

            throw new InvalidOperationException("Network error. Please check your internet connection.");
        }
        catch (TaskCanceledException ex)
        {
            Debug.WriteLine($"RegisterAsync error: {ex.Message}");
            throw new InvalidOperationException("Server unavailable. Please try later.");
        }
    }

    public async Task LoginAsync(string username, string password)
    {
        var request = new LoginDto(
            Username: username,
            Password: password
        );

        try
        {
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
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"LoginAsync error: {ex.Message}");

            if (ex.InnerException is SocketException { SocketErrorCode: SocketError.ConnectionRefused })
                throw new InvalidOperationException("Server unavailable. Please try later.");

            throw new InvalidOperationException("Network error. Please check your internet connection.");
        }
        catch (TaskCanceledException ex)
        {
            Debug.WriteLine($"LoginAsync error: {ex.Message}");
            throw new InvalidOperationException("Server unavailable. Please try later.");
        }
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