using HabitManager.Shared.Helpers;

namespace HabitManager.WebApp.Models
{
    public class HabitFormModel  // MI izveidoja šādu modeli kā analogu HabitFormViewModel īpašībām
    {
        public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public List<PeriodicityHelper.SelectionItem> Periodicity { get; set; } = PeriodicityHelper.ToSelectionItems();
    }
}
