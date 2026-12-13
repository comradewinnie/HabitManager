using HabitManager.Maui.Views;

namespace HabitManager.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(HabitFormPage), typeof(HabitFormPage));
            Routing.RegisterRoute(nameof(HabitDetailsPage), typeof(HabitDetailsPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
        }
    }
}
