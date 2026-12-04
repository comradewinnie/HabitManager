using HabitManager.Domain;

namespace HabitManager.Data
{
    public interface IHabitRepository
    {
        Task<IEnumerable<Habit>> GetUserHabitsAsync(string userId);  // tikai paša lietotāja ieradumiem, nevis jebkura lietotāja, tāpēc nav nullable
        Task<Habit?> GetHabitAsync(Guid id);
        Task<IReadOnlyList<CompletionRecord>> GetHabitCompletionHistoryAsync(Guid id);
        Task AddHabitAsync(Habit hb);
        Task UpdateHabitDetailsAsync(Guid id, string title, string description, List<DayOfWeek> periodicity);
        Task UpdateHabitStatusAsync(Guid id);
        Task AddCompletionRecordAsync(Guid habitId, DateTime completedAt);
        Task DeleteHabitAsync(Guid id);
    }
}