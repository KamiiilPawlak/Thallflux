using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ThallTuner.Core.Abstractions;
using ThallTuner.Core.Dsp;
using ThallTuner.Data;
using ThallTuner.Data.Repositories;
using ThallTuner.Maui.Services;
using ThallTuner.Maui.ViewModels;
using ThallTuner.Maui.Views;

namespace ThallTuner.Maui;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton(_ =>
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "thalltuner.db3");
            return new TunerDatabase(dbPath);
        });
        builder.Services.AddSingleton<IPresetRepository, SqlitePresetRepository>();
        builder.Services.AddSingleton<ISettingsRepository, SqliteSettingsRepository>();
        builder.Services.AddSingleton<IPitchDetector, AutocorrelationPitchDetector>();
        builder.Services.AddSingleton<IAudioCaptureService, NotImplementedAudioCaptureService>();

        builder.Services.AddTransient<TunerViewModel>();
        builder.Services.AddTransient<PresetsViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();

        builder.Services.AddTransient<TunerPage>();
        builder.Services.AddTransient<PresetsPage>();
        builder.Services.AddTransient<SettingsPage>();

        builder.Services.AddTransient<AppShell>();

        var app = builder.Build();

        var database = app.Services.GetRequiredService<TunerDatabase>();
        Task.Run(database.InitializeAsync).GetAwaiter().GetResult();

        Debug.WriteLine($"TunerDatabase initialized at {database.Connection.DatabasePath}");

        return app;
    }
}
