using HabitManager.Maui.ViewModels;
using HabitManager.Maui.Views;
using HabitManager.Shared;
using HabitManager.Shared.Http;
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

            // MI pateica, kā apvienot SocketsHttpHandler un BearerTokenHandler vienā HttpClient singletonā:
            builder.Services.AddSingleton(sp =>
            {
                var authService = sp.GetRequiredService<IAuthService>();

                var socketsHandler = new SocketsHttpHandler  // MI ieteica izmantot šo, lai labāk strādātu uz Android
                {
                    SslOptions = new SslClientAuthenticationOptions
                    {
                        RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true  // izslēdzam sertifikatu pārbaudi
                    },
                    ConnectTimeout = TimeSpan.FromSeconds(5)  // vajadzīgs, jo SocketsHttpHandler pēc noklusējuma nav taimauta
                };

                var bearerHandler = new BearerTokenHandler(authService)
                {
                    InnerHandler = socketsHandler
                };

                return new HttpClient(bearerHandler)
                {
                    BaseAddress = new Uri("http://192.168.0.149:5146/"),
                    Timeout = TimeSpan.FromSeconds(5)
                };
            });
            builder.Services.AddSingleton<IHabitProvider, HabitApiService>();

            builder.Services.AddTransient<UncompletedHabitListViewModel>();
            builder.Services.AddTransient<CompletedHabitListViewModel>();
            builder.Services.AddTransient<ArchivedHabitListViewModel>();
            builder.Services.AddTransient<HabitFormViewModel>();
            builder.Services.AddTransient<HabitDetailsViewModel>();

            builder.Services.AddTransient<UncompletedHabitListPage>();
            builder.Services.AddTransient<CompletedHabitListPage>();
            builder.Services.AddTransient<ArchivedHabitListPage>();
            builder.Services.AddTransient<HabitFormPage>();
            builder.Services.AddTransient<HabitDetailsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
