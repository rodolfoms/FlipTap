using FlipTap.Services;
using FlipTap.ViewModels;
using Microsoft.Extensions.Logging;

namespace FlipTap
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

            // Services
            builder.Services.AddSingleton<ICoinFlipService, CoinFlipService>();
            builder.Services.AddSingleton<ISettingsService, SettingsService>();

            // ViewModels
            builder.Services.AddSingleton<MainViewModel>();

            // Pages
            builder.Services.AddSingleton<MainPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
