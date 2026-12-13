using HabitManager.Shared.Services;

namespace HabitManager.WebApp.Services;

public sealed class MvcAuthService : BaseAuthService  // saģenerēja MI
{
    private const string TokenSessionKey = "HabitManager.Jwt";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MvcAuthService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        : base(httpClient)
    {
        _httpContextAccessor = httpContextAccessor;  // caur IHttpContextAccessor ieguvam piekļuvi pašreizējam pieprasījumam
    }

    public override Task<string?> GetTokenAsync()
    {
        var session = _httpContextAccessor.HttpContext?.Session;  // glabājam tokenu sesijā (nodzēšas pēc HabitManager.WebApp.exe pārstartēšanas)
        var token = session?.GetString(TokenSessionKey);
        return Task.FromResult(token);
    }

    protected override Task SaveTokenAsync(string token)
    {
        var session = _httpContextAccessor.HttpContext?.Session
            ?? throw new InvalidOperationException("HttpContext or Session is unavailable.");

        session.SetString(TokenSessionKey, token);
        return Task.CompletedTask;
    }

    protected override Task ClearTokenAsync()
    {
        _httpContextAccessor.HttpContext?.Session.Remove(TokenSessionKey);
        return Task.CompletedTask;
    }
}