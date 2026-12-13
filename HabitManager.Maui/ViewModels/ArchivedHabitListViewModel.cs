using CommunityToolkit.Mvvm.Input;
using HabitManager.Domain;
using HabitManager.Shared.Exceptions;
using HabitManager.Shared.Mappings;
using HabitManager.Shared.Services;
using System.Collections.ObjectModel;

namespace HabitManager.Maui.ViewModels
{
    public partial class ArchivedHabitListViewModel : HabitListViewModel
    {
        public ArchivedHabitListViewModel(IHabitProvider habitProvider, IAuthService authService) : base(habitProvider, authService)
        {
        }

        [RelayCommand]
        public override async Task LoadHabitsAsync()
        {
            try
            {
                var allHabits = await _habitProvider.GetUserHabitsAsync();

                var archivedHabits = allHabits.Where(hb => hb.Status == Status.Archived).Select(hb => hb.ToDomain()).ToList();  // MI ieteica pārveidot .ToList()
                Habits = new ObservableCollection<Habit>(archivedHabits);
            }
            catch (UnauthorizedApiException ex)  // ja lietotājs nav autorizēts
            {
                if (ex.HasUserMessage)  // ja no servera atnāca kļūdas teksts
                    await Shell.Current.DisplayAlertAsync("Error", ex.Detail, "OK");
                Habits.Clear();
                // notiek pārvirze uz pieteikšanas lapu (ja neatnāca kļūdas teksts, nerādīsim nekādu logu)
            }
            catch (InvalidOperationException ex)  // ja nav šāda lietotāja vai nav pieejams serveris
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                Habits.Clear();  // MI ieteica šo, lai sarakstā nebūtu elementu no iepriekšējas ielādes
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
            catch (UnauthorizedApiException ex)
            {
                if (ex.HasUserMessage)
                    await Shell.Current.DisplayAlertAsync("Error", ex.Detail, "OK");
            }
            catch (InvalidOperationException ex)  // ja nav šāda ieraduma vai nav pieejams serveris
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }
    }
}