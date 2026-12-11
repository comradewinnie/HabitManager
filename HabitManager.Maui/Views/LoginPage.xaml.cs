using HabitManager.Maui.ViewModels;

namespace HabitManager.Maui.Views;

public partial class LoginPage : ContentPage
{
    private LoginViewModel _vm;

    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }
}