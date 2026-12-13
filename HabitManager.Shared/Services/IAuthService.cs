namespace HabitManager.Shared.Services;

public interface IAuthService  // saģenerēja MI
{
    Task LoginAsync(string username, string password);
    Task LogoutAsync();
    Task<string?> GetTokenAsync();
    Task<bool> IsAuthenticatedAsync();
}