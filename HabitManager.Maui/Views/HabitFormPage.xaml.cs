using HabitManager.Maui.ViewModels;
using HabitManager.Shared.Services;

namespace HabitManager.Maui.Views;

public partial class HabitFormPage : ContentPage  // nokopēts no "UzdevumuParvaldnieks"
{
    public HabitFormPage(IHabitProvider hp, IUserService us)
    {
        InitializeComponent();
        BindingContext = new HabitFormViewModel(hp, us);
    }
}