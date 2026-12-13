using HabitManager.Maui.ViewModels;

namespace HabitManager.Maui.Views;

public partial class RegisterPage : ContentPage
{
    private RegisterViewModel _vm;

    public RegisterPage(RegisterViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }
}