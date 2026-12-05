using HabitManager.Models;

namespace HabitManager.Shared.Services
{
    public interface IHabitProvider   // adaptēts pēc "UzdevumuParvaldnieks" piemēra
    {
        Task<IEnumerable<HabitDto>> GetUserHabitsAsync(string userId);
        Task<HabitDto> GetHabitAsync(Guid id);
        Task<IReadOnlyList<CompletionRecordDto>> GetHabitCompletionHistoryAsync(Guid id);
        Task CreateHabitAsync(CreateHabitDto dto);
        Task MarkAsCompleteAsync(MarkHabitAsCompleteDto dto);
        Task UpdateHabitAsync(Guid id, UpdateHabitDto dto);
        Task ToggleHabitStatusAsync(Guid id);
        Task DeleteHabitAsync(Guid id);
    }
}
