using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabitManager.Domain;
using HabitManager.Shared.Services;
using HabitManager.Maui.Views;
using System.Collections.ObjectModel;
using HabitManager.Shared;

namespace HabitManager.Maui.ViewModels
{
    public abstract partial class HabitListViewModel : ObservableObject   // adaptēts pēc "UzdevumuParvaldnieks" piemēra
    {
        protected IHabitProvider _habitProvider;
        protected IAuthService _authService;

        [ObservableProperty]
        protected ObservableCollection<Habit> _habits = new();

        public HabitListViewModel(IHabitProvider habitProvider, IAuthService authService)
        {
            _habitProvider = habitProvider;
            _authService = authService;
            LoadHabitsAsync();  // lai rādītu sarakstu, kad pirmo reizi atvēram lapu
        }

        public abstract Task LoadHabitsAsync();  // lai atjaunotu katru reizi, kad atgriežamies lapā

        [RelayCommand]
        public async Task ShowHabitDetailsAsync(Habit hb)
        {
            if (hb is null)
                return;

            await Shell.Current.GoToAsync($"{nameof(HabitDetailsPage)}", new Dictionary<string, object>
            {
                { "HabitToShow", hb }
            });
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            await _authService.LogoutAsync();
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }
    }
}
