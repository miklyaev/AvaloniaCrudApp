using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaCrudApp.UI.Infrastructure;
using AvaloniaCrudApp.UI.ViewModels;
using AvaloniaCrudApp.UI.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;

namespace AvaloniaCrudApp.UI;

public partial class App : Application
{
    private IServiceProvider? _serviceProvider;
    private IServiceScope? _rootScope;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Build configuration
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
#if DEBUG
        if (string.IsNullOrWhiteSpace(environment)) environment = "Development";
#else
        if (string.IsNullOrWhiteSpace(environment)) environment = "Production";
#endif

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .Build();

        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(config)
            .CreateLogger();

        var services = new ServiceCollection();

        // Use centralized service configuration
        services.AddAppServices(config, string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase));

        _serviceProvider = services.BuildServiceProvider();
        // create a root scope and keep it for app lifetime so scoped services remain available
        _rootScope = _serviceProvider.CreateScope();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainVm = _rootScope.ServiceProvider.GetRequiredService<MainWindowViewModel>();

            desktop.MainWindow = new MainWindow
            {
                DataContext = mainVm,
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}