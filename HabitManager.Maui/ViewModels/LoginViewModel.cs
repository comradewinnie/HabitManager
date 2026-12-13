using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabitManager.Maui.Views;
using HabitManager.Shared.Services;

namespace HabitManager.Maui.ViewModels;

public partial class LoginViewModel : ObservableObject  // saģenerēja MI
{
    private IAuthService _authService;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Error", "Enter username and password", "OK");
            return;
        }

        try
        {
            await _authService.LoginAsync(Username.Trim(), Password);  // MI ieteica Trim(), lai noņemtu kļūdainas atstarpes sākumā/beigās
            await Shell.Current.GoToAsync($"//{nameof(UncompletedHabitListPage)}");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task GoToRegisterAsync()
    {
        await Shell.Current.GoToAsync(nameof(RegisterPage));
    }
}