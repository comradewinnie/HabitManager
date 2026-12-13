using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HabitManager.Maui.Views;
using HabitManager.Shared.Services;

namespace HabitManager.Maui.ViewModels;

public partial class RegisterViewModel : ObservableObject
{
    private IAuthService _authService;

    public RegisterViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [RelayCommand]
    private async Task RegisterAsync()
    {
        var trimmedUsername = Username?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(trimmedUsername) || trimmedUsername.Length < 3 || trimmedUsername.Length > 30)
        {
            await Shell.Current.DisplayAlertAsync("Error", "Username must be between 3 and 30 characters.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Error", "Password cannot be empty.", "OK");
            return;
        }

        try
        {
            await _authService.RegisterAsync(trimmedUsername, Password);
            await Shell.Current.GoToAsync($"//{nameof(UncompletedHabitListPage)}");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task GoToLoginAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
