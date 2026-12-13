using CommunityToolkit.Mvvm.Input;
using HabitManager.Domain;
using HabitManager.Maui.Views;
using HabitManager.Models;
using HabitManager.Shared.Exceptions;
using HabitManager.Shared.Mappings;
using HabitManager.Shared.Services;
using System.Collections.ObjectModel;

namespace HabitManager.Maui.ViewModels
{
    public partial class UncompletedHabitListViewModel : HabitListViewModel
    {
        public UncompletedHabitListViewModel(IHabitProvider habitProvider, IAuthService authService) : base(habitProvider, authService)
        {
        }

        [RelayCommand]
        public async Task AddHabitAsync()
        {
            await Shell.Current.GoToAsync(nameof(HabitFormPage));
        }

        [RelayCommand]
        public override async Task LoadHabitsAsync()
        {
            try
            {
                var allHabits = await _habitProvider.GetUserHabitsAsync();

                var uncompletedHabits = allHabits.Select(hb => hb.ToDomain()).Where(h => h.Status != Status.Archived && !h.WasCompletedToday()).ToList();
                Habits = new ObservableCollection<Habit>(uncompletedHabits);
            }
            catch (UnauthorizedApiException ex)
            {
                if (ex.HasUserMessage)
                    await Shell.Current.DisplayAlertAsync("Error", ex.Detail, "OK");
                Habits.Clear();
            }
            catch (InvalidOperationException ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                Habits.Clear();
            }
        }

        [RelayCommand]
        private async Task MarkHabitAsCompleteAsync(Habit hb)
        {
            if (hb == null)
                return;

            string date = await Shell.Current.DisplayPromptAsync(  // saģenerēja MI
                title: "Complete Habit",
                message: "Enter completion date:",
                accept: "OK",
                cancel: "Cancel",
                placeholder: "DD.MM.YYYY",
                initialValue: DateTime.Now.ToString("dd.MM.yyyy"));

            if (string.IsNullOrWhiteSpace(date))
                return;

            string time = await Shell.Current.DisplayPromptAsync(
                title: "Complete Habit",
                message: "Enter completion time (HH:mm):",
                accept: "OK",
                cancel: "Cancel",
                placeholder: "HH:mm",
                initialValue: DateTime.Now.ToString("HH:mm"));

            if (string.IsNullOrWhiteSpace(time))
                return;

            try
            {
                if (DateOnly.TryParse(date, out DateOnly selectedDate) && TimeOnly.TryParse(time, out TimeOnly selectedTime))
                {
                    DateTime selectedDateTime = selectedDate.ToDateTime(selectedTime);  // MI ieteica, kā apvienot datumu ar laiku

                    var dto = new MarkHabitAsCompleteDto(
                        HabitId: hb.Id,
                        CompletedAt: selectedDateTime
                    );
                    await _habitProvider.MarkAsCompleteAsync(dto);

                    hb.MarkAsComplete(selectedDateTime);

                    if (selectedDateTime.Date == DateTime.Now.Date)
                    {
                        Habits.Remove(hb);  // MI atgādināja, ka vajag noņemt objektu no observable saraksta, lai saraksts uzreiz atjauninātos
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Invalid date or time format.", "OK");
                }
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