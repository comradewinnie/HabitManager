using HabitManager.Domain;

namespace HabitManager.Data;

public interface IUserRepository
{
    Task<User?> GetUserAsync(string username);
    Task AddUserAsync(User user);
}