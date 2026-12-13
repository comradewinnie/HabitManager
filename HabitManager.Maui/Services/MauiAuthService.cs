using HabitManager.Shared.Services;

namespace HabitManager.Maui.Services;

public sealed class MauiAuthService : BaseAuthService  // saģenerēja MI
{
    private const string TokenKey = "habit_manager_jwt";

    public MauiAuthService(HttpClient httpClient) : base(httpClient)
    {
    }

    public override async Task<string?> GetTokenAsync()
    {
        return await SecureStorage.Default.GetAsync(TokenKey);  // glabājam tokenu drošā sistēmas krātuvē
    }

    protected override async Task SaveTokenAsync(string token)
    {
        await SecureStorage.Default.SetAsync(TokenKey, token);
    }

    protected override Task ClearTokenAsync()
    {
        SecureStorage.Default.Remove(TokenKey);
        return Task.CompletedTask;
    }
}