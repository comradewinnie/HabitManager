namespace HabitManager.Models
{
    public record CreateHabitDto(
        string Title,
        List<DayOfWeek> Periodicity,
        string? Description = null
    );
}
