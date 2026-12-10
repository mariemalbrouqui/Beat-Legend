using Beat_Legend.VuesModeles;
using Beat_Legend.Vues;
using Beat_Legend.Services;
using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;

namespace Beat_Legend
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });


    		builder.Logging.AddDebug();

            builder.Services.AddSingleton<ServiceApi>();
            builder.Services.AddTransient<ConnexionPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<InscriptionPageVueModeles>();
            builder.Services.AddTransient<InscriptionPage>();
            return builder.Build();
        }
    }
}
