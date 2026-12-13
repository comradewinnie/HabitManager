using HabitManager.Maui.Services;
using HabitManager.Maui.ViewModels;
using HabitManager.Maui.Views;
using HabitManager.Shared;
using HabitManager.Shared.Services;
using Microsoft.Extensions.Logging;
using System.Net.Security;

namespace HabitManager.Maui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // HttpClient bez BearerTokenHandler pieprasījumiem neaizsargātiem endpointiem:
            var socketsHandler = new SocketsHttpHandler  // MI ieteica izmantot šo, lai labāk strādātu uz Android
            {
                SslOptions = new SslClientAuthenticationOptions
                {
                    RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true  // izslēdzam sertifikatu pārbaudi
                },
                ConnectTimeout = TimeSpan.FromSeconds(5)  // vajadzīgs, jo SocketsHttpHandler pēc noklusējuma nav taimauta
            };

            var httpClient = new HttpClient(socketsHandler)
            {
                BaseAddress = new Uri("http://192.168.0.149:5146/"),
                Timeout = TimeSpan.FromSeconds(5)
            };

            builder.Services.AddSingleton<IAuthService>(new MauiAuthService(httpClient));
            // HttpClient ar BearerTokenHandler pieprasījumiem aizsargātiem endpointiem:
            builder.Services.AddSingleton(sp =>
            {
                var authService = sp.GetRequiredService<IAuthService>();

                var socketsHandler = new SocketsHttpHandler
                {
                    SslOptions = new SslClientAuthenticationOptions
                    {
                        RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true
                    },
                    ConnectTimeout = TimeSpan.FromSeconds(5)
                };

                var bearerHandler = new BearerTokenHandler(authService)
                {
                    InnerHandler = socketsHandler  // MI pateica, kā apvienot SocketsHttpHandler un BearerTokenHandler vienā HttpClient singletonā
                };

                bearerHandler.OnUnauthorizedAsync += async () =>  // MI pateica, kā pierakstīties notikumam
                {
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        if (Shell.Current is not null)
                            await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                    });
                };

                var httpClient = new HttpClient(bearerHandler)
                {
                    BaseAddress = new Uri("http://192.168.0.149:5146/"),
                    Timeout = TimeSpan.FromSeconds(5)
                };

                return httpClient;
            });
            builder.Services.AddSingleton<IHabitProvider, HabitApiService>();

            builder.Services.AddTransient<UncompletedHabitListViewModel>();
            builder.Services.AddTransient<CompletedHabitListViewModel>();
            builder.Services.AddTransient<ArchivedHabitListViewModel>();
            builder.Services.AddTransient<HabitFormViewModel>();
            builder.Services.AddTransient<HabitDetailsViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();

            builder.Services.AddTransient<UncompletedHabitListPage>();
            builder.Services.AddTransient<CompletedHabitListPage>();
            builder.Services.AddTransient<ArchivedHabitListPage>();
            builder.Services.AddTransient<HabitFormPage>();
            builder.Services.AddTransient<HabitDetailsPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<StartupPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
