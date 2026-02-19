using GamePlan.ViewModels;
using GamePlan.Views;
using Microsoft.Extensions.Logging;




namespace GamePlan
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
            builder.Services.AddTransient<SignIn>();
            builder.Services.AddTransient<SignInViewModel>();
            builder.Services.AddTransient<MainPage>(); // רישום ה-MainPage

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
