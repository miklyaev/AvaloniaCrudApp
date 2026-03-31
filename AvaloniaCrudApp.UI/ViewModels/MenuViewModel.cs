using System.Reactive;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AvaloniaCrudApp.UI.Services;
using ReactiveUI;

namespace AvaloniaCrudApp.UI.ViewModels;

public class MenuViewModel : ViewModelBase
{
    private readonly IImportExportService _importExportService;

    public ReactiveCommand<Unit, Unit> ImportCommand { get; }
    public ReactiveCommand<Unit, Unit> ExportCommand { get; }
    public ReactiveCommand<Unit, Unit> CloseCommand { get; }

    public MenuViewModel(IImportExportService importExportService)
    {
        _importExportService = importExportService;

        ImportCommand = ReactiveCommand.CreateFromTask(ImportAsync);
        ExportCommand = ReactiveCommand.CreateFromTask(ExportAsync);
        CloseCommand = ReactiveCommand.Create(Close);
    }

    private async Task ImportAsync()
    {
        await _importExportService.ImportAsync();
    }

    private async Task ExportAsync()
    {
        await _importExportService.ExportAsync();
    }

    private void Close()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow?.Close();
        }
    }
}
