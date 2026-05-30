using Blazored.LocalStorage;
using Microsoft.Extensions.Logging;
using POS_Cafe.Services;

namespace POS_Cafe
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
                });

            builder.Services.AddMauiBlazorWebView();

            builder.Services.AddScoped(sp =>
            new HttpClient
            {
                BaseAddress =
                    new Uri("https://localhost:7277/")
            });

            builder.Services.AddScoped<AuthService>();
            builder.Services.AddBlazoredLocalStorage();
            builder.Services.AddScoped<UserService>();

#if DEBUG


            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
