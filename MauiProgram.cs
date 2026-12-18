using AtlasFlow.Services;
using AtlasFlow.Views;
using Microsoft.Extensions.Logging;

namespace AtlasFlow;

// Configures MAUI services, fonts, and dependency injection
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Register networking, data service, and pages for dependency injection
        builder.Services.AddSingleton<HttpClient>();
        builder.Services.AddSingleton<CountryService>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<CountryDetailPage>();

        return builder.Build();
    }
}