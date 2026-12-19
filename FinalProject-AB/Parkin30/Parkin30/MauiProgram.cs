using Microsoft.Extensions.Logging;
using Parkin30.Services;
using Parkin30.ViewModels;
using Parkin30.Views;

namespace Parkin30;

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

        // רישום שירות מסד הנתונים כ-Singleton
        builder.Services.AddSingleton<IDatabaseService, SQLiteDatabaseService>();

        // רישום ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<FeedViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<AdminViewModel>();
        builder.Services.AddTransient<MyVehiclesViewModel>();
        builder.Services.AddTransient<AddEditVehicleViewModel>();
        builder.Services.AddTransient<AddPostViewModel>();
        builder.Services.AddTransient<WelcomeViewModel>();
        builder.Services.AddTransient<ContactViewModel>();

        // רישום Views
        builder.Services.AddTransient<LoginView>();
        builder.Services.AddTransient<RegisterView>();
        builder.Services.AddTransient<FeedView>();
        builder.Services.AddTransient<ProfileView>();
        builder.Services.AddTransient<AdminView>();
        builder.Services.AddTransient<MyVehiclesView>();
        builder.Services.AddTransient<AddEditVehicleView>();
        builder.Services.AddTransient<AddPostView>();
        builder.Services.AddTransient<WelcomeView>();
        builder.Services.AddTransient<ContactView>();
        builder.Services.AddTransient<AboutView>();
        builder.Services.AddTransient<TipsView>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}