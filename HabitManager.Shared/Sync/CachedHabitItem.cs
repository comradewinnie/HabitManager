using HabitManager.Models;

namespace HabitManager.Shared.Sync;

public sealed class CachedHabitItem  // saģenerēja MI
{
    public Guid LocalHabitId { get; set; } = Guid.NewGuid();  // vienmēr ir
    public HabitDto Habit { get; set; }
}