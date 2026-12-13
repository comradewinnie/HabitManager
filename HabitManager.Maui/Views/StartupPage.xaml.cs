using HabitManager.Shared.Services;

namespace HabitManager.Maui.Views;

public partial class StartupPage : ContentPage  // saģenerēja MI
{
    private readonly IAuthService _authService;

    public StartupPage(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var isAuthenticated = await _authService.IsAuthenticatedAsync();

        var targetRoute = isAuthenticated
            ? $"//{nameof(UncompletedHabitListPage)}"
            : $"//{nameof(LoginPage)}";

        await Shell.Current.GoToAsync(targetRoute);
    }
}