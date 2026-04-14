using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using AvaloniaCrudApp.UI.ViewModels.Base;
using AvaloniaCrudApp.UI.ViewModels.Dialogs;
using AvaloniaCrudApp.UI.Views.Dialogs;
using DbService.Models;
using System.Collections.Generic;

namespace AvaloniaCrudApp.UI.Services;

public class DialogService : IDialogService
{
    private Window? GetMainWindow()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow;
        }
        return null;
    }

    public async Task<bool> ShowConfirmDialogAsync(string title, string message)
    {
        var vm = new ConfirmDialogViewModel(title, message);
        var view = new ConfirmDialogView { DataContext = vm };
        var owner = GetMainWindow();
        if (owner != null)
        {
            return await view.ShowDialog<bool>(owner);
        }
        return false;
    }

    public async Task<T?> ShowEditDialogAsync<T>(string title, T entity) where T : class
    {
        var owner = GetMainWindow();
        if (owner == null) return null;

        if (entity is TAuthor author)
        {
            var vm = new AuthorDialogViewModel(title, author);
            var view = new AuthorDialogView { DataContext = vm };
            return await view.ShowDialog<TAuthor>(owner) as T;
        }
        
        return null;
    }

    // Overload for Book with authors list
    public async Task<TBook?> ShowBookEditDialogAsync(string title, IEnumerable<TAuthor> authors, TBook? book = null)
    {
        var owner = GetMainWindow();
        if (owner == null) return null;

        var vm = new BookDialogViewModel(title, authors, book);
        var view = new BookDialogView { DataContext = vm };
        return await view.ShowDialog<TBook>(owner);
    }

    public async Task<string?> ShowRabbitMqMessageDialogAsync(string title)
    {
        var owner = GetMainWindow();
        if (owner == null) return null;

        var vm = new RabbitMqMessageDialogViewModel(title);
        var view = new RabbitMqMessageDialogView { DataContext = vm };
        return await view.ShowDialog<string?>(owner);
    }
}
