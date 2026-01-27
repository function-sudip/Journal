using Microsoft.Extensions.Logging;
using OnePiece.Services;
using OnePiece.Data;
using QuestPDF.Infrastructure;
namespace OnePiece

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

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            // Add DbContext
            builder.Services.AddDbContext<AppDbContext>();

            // Add Services
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IJournalService, JournalService>();
            builder.Services.AddScoped<CurrentUserService>();
            builder.Services.AddScoped<DownloadService>();
            builder.Services.AddScoped < AnalyticsService>();

            QuestPDF.Settings.License = LicenseType.Community;


            var app = builder.Build();

            // Ensure database is created
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            return app;
        }
    }
}
