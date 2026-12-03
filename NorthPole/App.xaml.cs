using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NorthPole.Models;
using Uno.Extensions;
using Uno.Resizetizer;

namespace NorthPole;

public partial class App : Application
{
    /// <summary>
    /// Initializes the singleton application object. This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        // Before InitializeComponent: bindings created earlier are never validated.
        Uno.UI.FeatureConfiguration.InputValidation.IsEnabled = true;
        this.InitializeComponent();
    }

    /// <summary>Where NorthPole.AppHost serves the API. Used when Aspire injects no address: a run without the AppHost, and the WebAssembly head.</summary>
    public const string ApiFallbackAddress = "http://localhost:5080";

    /// <summary>The services of the Letter (validation) and Workshop (Aspire) tabs. Pages still create their view models themselves.</summary>
    public static IHost Host { get; } = new HostBuilder()
        // A plain HostBuilder reads no environment variable by itself. DOTNET_ENVIRONMENT gates the telemetry export,
        // and Aspire passes the dashboard endpoint (OTEL_*) and the API address (services__api__http__0) as variables.
        .ConfigureHostConfiguration(config => config.AddEnvironmentVariables("DOTNET_"))
        .ConfigureAppConfiguration(config => config
            .AddInMemoryCollection([new("services:api:http:0", ApiFallbackAddress)])
            .AddEnvironmentVariables())
        .UseValidation(configure: validation => validation.Validator<Letter, LetterValidator>())
        // One retry instead of three: with the API stopped, the error state shows after about 10 seconds.
        .UseServiceDefaults(defaults => defaults.ConfigureResilience = resilience => resilience.Retry.MaxRetryAttempts = 1)
        .ConfigureServices(services => services.AddHttpClient<NorthPoleApi>(http => http.BaseAddress = new("https+http://api")))
        .Build();

    protected Window? MainWindow { get; private set; }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new Window { Title = "North Pole Workshop" };
        // Maximized: the demo is meant to be screen-shared.
        (MainWindow.AppWindow.Presenter as Microsoft.UI.Windowing.OverlappedPresenter)?.Maximize();
#if DEBUG
        // Nothing of Studio's over the app while it is screen-shared: no Hot Reload indicator, no Hot Design on start.
        MainWindow.UseStudio(showHotReloadIndicator: false, launchHotDesignOnStart: false);
#endif


        // Do not repeat app initialization when the Window already has content,
        // just ensure that the window is active
        if (MainWindow.Content is not Frame rootFrame)
        {
            // Create a Frame to act as the navigation context and navigate to the first page
            rootFrame = new Frame();

            // Place the frame in the current Window
            MainWindow.Content = rootFrame;

            rootFrame.NavigationFailed += OnNavigationFailed;
        }

        if (rootFrame.Content == null)
        {
            // When the navigation stack isn't restored navigate to the first page,
            // configuring the new page by passing required information as a navigation
            // parameter
            rootFrame.Navigate(typeof(MainPage), args.Arguments);
        }

        MainWindow.SetWindowIcon();
        _ = StartHostAsync();
        // Ensure the current window is active
        MainWindow.Activate();

        // Self-check: drives the whole demo, saves screenshots and a log to this folder, then exits.
        if (Environment.GetEnvironmentVariable("NORTHPOLE_TOUR") is { Length: > 0 } tourFolder && rootFrame.Content is MainPage mainPage)
        {
            _ = mainPage.RunTourAsync(tourFolder);
        }
    }

    // Starts the hosted services, which is what exports the telemetry to the Aspire dashboard.
    private static async Task StartHostAsync()
    {
        try
        {
            await Host.StartAsync();
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"The host failed to start: {e}");
        }
    }

    /// <summary>
    /// Invoked when Navigation to a certain page fails
    /// </summary>
    /// <param name="sender">The Frame which failed navigation</param>
    /// <param name="e">Details about the navigation failure</param>
    void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
    {
        throw new InvalidOperationException($"Failed to load {e.SourcePageType.FullName}: {e.Exception}");
    }

    /// <summary>
    /// Configures global Uno Platform logging
    /// </summary>
    public static void InitializeLogging()
    {
#if DEBUG
        // Logging is disabled by default for release builds, as it incurs a significant
        // initialization cost from Microsoft.Extensions.Logging setup. If startup performance
        // is a concern for your application, keep this disabled. If you're running on the web or
        // desktop targets, you can use URL or command line parameters to enable it.
        //
        // For more performance documentation: https://platform.uno/docs/articles/Uno-UI-Performance.html

        var factory = LoggerFactory.Create(builder =>
        {
#if __WASM__
            builder.AddProvider(new global::Uno.Extensions.Logging.WebAssembly.WebAssemblyConsoleLoggerProvider());
#elif __IOS__
            builder.AddProvider(new global::Uno.Extensions.Logging.OSLogLoggerProvider());

            // Log to the Visual Studio Debug console
            builder.AddConsole();
#else
            builder.AddConsole();
#endif

            // Exclude logs below this level
            builder.SetMinimumLevel(LogLevel.Information);

            // Default filters for Uno Platform namespaces
            builder.AddFilter("Uno", LogLevel.Warning);
            builder.AddFilter("Windows", LogLevel.Warning);
            builder.AddFilter("Microsoft", LogLevel.Warning);

            // Generic Xaml events
            // builder.AddFilter("Microsoft.UI.Xaml", LogLevel.Debug );
            // builder.AddFilter("Microsoft.UI.Xaml.VisualStateGroup", LogLevel.Debug );
            // builder.AddFilter("Microsoft.UI.Xaml.StateTriggerBase", LogLevel.Debug );
            // builder.AddFilter("Microsoft.UI.Xaml.UIElement", LogLevel.Debug );
            // builder.AddFilter("Microsoft.UI.Xaml.FrameworkElement", LogLevel.Trace );

            // Layouter specific messages
            // builder.AddFilter("Microsoft.UI.Xaml.Controls", LogLevel.Debug );
            // builder.AddFilter("Microsoft.UI.Xaml.Controls.Layouter", LogLevel.Debug );
            // builder.AddFilter("Microsoft.UI.Xaml.Controls.Panel", LogLevel.Debug );

            // builder.AddFilter("Windows.Storage", LogLevel.Debug );

            // Binding related messages
            // builder.AddFilter("Microsoft.UI.Xaml.Data", LogLevel.Debug );
            // builder.AddFilter("Microsoft.UI.Xaml.Data", LogLevel.Debug );

            // Binder memory references tracking
            // builder.AddFilter("Uno.UI.DataBinding.BinderReferenceHolder", LogLevel.Debug );

            // DevServer and HotReload related
            // builder.AddFilter("Uno.UI.RemoteControl", LogLevel.Information);

            // Debug JS interop
            // builder.AddFilter("Uno.Foundation.WebAssemblyRuntime", LogLevel.Debug );
        });

        global::Uno.Extensions.LogExtensionPoint.AmbientLoggerFactory = factory;

#if HAS_UNO
        global::Uno.UI.Adapter.Microsoft.Extensions.Logging.LoggingAdapter.Initialize();
#endif
#endif
    }
}
