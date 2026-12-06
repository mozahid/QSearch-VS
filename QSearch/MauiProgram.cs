using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using Microsoft.Maui.LifecycleEvents;
#if MAUI_DEVFLOW
using Microsoft.Maui.DevFlow.Agent;
#endif
namespace QSearch;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureLifecycleEvents(events =>
            {
        #if WINDOWS
                events.AddWindows(windows => windows.OnWindowCreated(window =>
                {
                    var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
                    var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
                    var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);

                    if (appWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
                        presenter.Maximize();
                }));
        #endif
            })
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                // fonts.AddFont("Tahoma.ttf", "Tahoma");
                fonts.AddFont("MaterialIconsOutlined-Regular.otf", "MaterialIconsOutlined-Regular");
                fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons-Regular");
                fonts.AddFont("NotoNaskhArabic-Regular.ttf", "NotoArabic");
                fonts.AddFont("Lateef-Bold.ttf", "Lateef");
                fonts.AddFont("IndoPak.ttf", "IndoPak");
                fonts.AddFont("AlQalam.ttf", "Qalam");
                fonts.AddFont("OpenSansRegular.ttf", "OpenSansRegular");
                fonts.AddFont("MeQuran.ttf", "MeQuran");
                fonts.AddFont("NotoNastaliqUrdu-VariableFont_wght.ttf", "Urdu");
                fonts.AddFont("hafs.ttf", "Uthmani");
            })
        .UseSentry(options => {
      // The DSN is the only required setting.
                    options.Dsn = "https://789270b71bcf6ca9f85d6daaf83f02ca@o4510241708113920.ingest.us.sentry.io/4510241709621248";

                    // Use debug mode if you want to see what the SDK is doing.
                    // Debug messages are written to stdout with Console.Writeline,
                    // and are viewable in your IDE's debug console or with 'adb logcat', etc.
                    // This option is not recommended when deploying your application.
                    //options.Debug = true;
                    options.DiagnosticLevel = SentryLevel.Error;
                    options.SendDefaultPii = true;
    // This option is recommended. It enables Sentry's "Release Health" feature.
                    options.AutoSessionTracking = false;
    // Enabling this option is recommended for client applications only. It ensures all threads use the same global scope.
                    options.IsGlobalModeEnabled = false;
    // Example sample rate for your transactions: captures 10% of transactions
                    options.TracesSampleRate = 0.1;
                    // Other Sentry options can be set here.
                });

#if DEBUG
		builder.Logging.AddDebug();
#endif
#if MAUI_DEVFLOW
        builder.AddMauiDevFlowAgent();
#endif

        //builder.Services.AddTransient<QSearch>();
		builder.Services.AddSingleton<QuranDB>();
#if ANDROID
		builder.Services.AddSingleton<IArabicTextLayout, global::QSearch.Platforms.Android.ArabicTextLayout>();
#elif IOS
		builder.Services.AddSingleton<IArabicTextLayout, global::QSearch.Platforms.iOS.ArabicTextLayout>();
#elif MACCATALYST
		builder.Services.AddSingleton<IArabicTextLayout, global::QSearch.Platforms.MacCatalyst.ArabicTextLayout>();
#elif WINDOWS
		builder.Services.AddSingleton<IArabicTextLayout, global::QSearch.Platforms.Windows.ArabicTextLayout>();
#endif
		return builder.Build();
	}
}
