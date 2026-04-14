using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using DbService.Models;
using DbService.Repositories;
using AvaloniaCrudApp.UI.ViewModels;
using AvaloniaCrudApp.UI.ViewModels.Base;
using AvaloniaCrudApp.UI.Services;
using Serilog;
using Dock.Model.Core;
using AvaloniaCrudApp.UI.Infrastructure;
using Bus;
using MassTransit;
using System;using System.Threading.Tasks;
namespace AvaloniaCrudApp.UI.Infrastructure;

public static class ServiceConfigurator
{
    public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration config, bool isDevelopment)
    {
        var conn = config.GetConnectionString("LearnDb");

        services.AddDbContext<LearnDbContext>(options =>
        {
            options.UseNpgsql(conn);

            // Use Serilog for EF Core logging if Serilog is configured in the host
            var loggerFactory = LoggerFactory.Create(lb => lb.AddSerilog());
            options.UseLoggerFactory(loggerFactory);

            if (isDevelopment)
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });

        // Repositories
        services.AddScoped<AuthorRepository>();
        services.AddScoped<BookRepository>();

        // Bus
        services.AddBusServices(config);

        // Services
        services.AddScoped<IDialogService, DialogService>();
        services.AddScoped<IImportExportService, ImportExportService>();
        // ViewModels
        services.AddScoped<AuthorsViewModel>();
        services.AddScoped<BooksViewModel>();
        services.AddScoped<TreeViewModel>();
        services.AddScoped<MenuViewModel>(sp => 
        {
            var importExport = sp.GetRequiredService<IImportExportService>();
            var dialog = sp.GetRequiredService<IDialogService>();
            var bus = sp.GetRequiredService<IBusService>();
            return new MenuViewModel(importExport, dialog, bus);
        });
        services.AddScoped<MainWindowViewModel>(sp =>
        {
            var mainLayout = sp.GetRequiredService<MainLayoutViewModel>();
            var menu = sp.GetRequiredService<MenuViewModel>();
            var dbContext = sp.GetRequiredService<LearnDbContext>();
            var busService = sp.GetRequiredService<IBusService>();
            var busControl = sp.GetRequiredService<IBusControl>();
            return new MainWindowViewModel(mainLayout, menu, dbContext, busService, busControl);
        });        // Factory for MainLayoutViewModel
        services.AddScoped<MainLayoutViewModel>(sp =>
        {
            var treeVm = sp.GetRequiredService<TreeViewModel>();
            var factory = new DockFactory(sp);
            
            Func<string, Task<object>> contentFactory = async tag =>
            {
                if (tag == "Authors")
                {
                    var vm = sp.GetRequiredService<AuthorsViewModel>();
                    await vm.LoadAsync();
                    return vm;
                }
                if (tag == "Books")
                {
                    var vm = sp.GetRequiredService<BooksViewModel>();
                    await vm.LoadAsync();
                    return vm;
                }
                throw new Exception($"Unknown tag: {tag}");
            };

            return new MainLayoutViewModel(factory, treeVm, contentFactory);
        });

        return services;
    }
}
