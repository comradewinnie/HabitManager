using CommunityToolkit.Mvvm.Input;
using HabitManager.Domain;
using HabitManager.Shared;
using HabitManager.Shared.Mappings;
using HabitManager.Shared.Services;
using System.Collections.ObjectModel;

namespace HabitManager.Maui.ViewModels
{
    public partial class CompletedHabitListViewModel : HabitListViewModel
    {
        public CompletedHabitListViewModel(IHabitProvider habitProvider, IAuthService authService) : base(habitProvider, authService)
        {
        }

        [RelayCommand]
        public override async Task LoadHabitsAsync()
        {
            try
            {
                var allHabits = await _habitProvider.GetUserHabitsAsync();

                var completedHabits = allHabits.Select(hb => hb.ToDomain()).Where(hb => hb.Status != Status.Archived && hb.WasCompletedToday()).ToList();
                Habits = new ObservableCollection<Habit>(completedHabits);
            }
            catch (InvalidOperationException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                Habits.Clear();
            }
        }

        [RelayCommand]
        private async Task ToggleHabitStatusAsync(Habit hb)
        {
            if (hb == null)
                return;

            try
            {
                await _habitProvider.ToggleHabitStatusAsync(hb.Id);

                hb.ToggleHabitStatus();
                Habits.Remove(hb);
            }
            catch (InvalidOperationException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }
    }
}