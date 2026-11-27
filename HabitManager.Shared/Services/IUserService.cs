namespace HabitManager.Shared.Services
{
    public interface IUserService
    {
        Task<string> GetCurrentUserIdAsync();
    }
}
