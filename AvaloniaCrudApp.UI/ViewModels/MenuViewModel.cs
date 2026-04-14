using System;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AvaloniaCrudApp.UI.Services;
using AvaloniaCrudApp.UI.ViewModels.Base;
using Bus;
using ReactiveUI;

namespace AvaloniaCrudApp.UI.ViewModels;

public class MenuViewModel : ViewModelBase
{
    private readonly IImportExportService _importExportService;
    private readonly IDialogService _dialogService;
    private readonly IBusService _busService;

    public ReactiveCommand<Unit, Unit> ImportCommand { get; }
    public ReactiveCommand<Unit, Unit> ExportCommand { get; }
    public ReactiveCommand<Unit, Unit> CloseCommand { get; }
    public ReactiveCommand<Unit, Unit> SendRabbitMqMessageCommand { get; }

    public MenuViewModel(IImportExportService importExportService, IDialogService dialogService, IBusService busService)
    {
        _importExportService = importExportService;
        _dialogService = dialogService;
        _busService = busService;

        ImportCommand = ReactiveCommand.CreateFromTask(ImportAsync);
        ExportCommand = ReactiveCommand.CreateFromTask(ExportAsync);
        CloseCommand = ReactiveCommand.Create(Close);
        SendRabbitMqMessageCommand = ReactiveCommand.CreateFromTask(SendRabbitMqMessageAsync);
    }

    private async Task SendRabbitMqMessageAsync()
    {
        var message = await _dialogService.ShowRabbitMqMessageDialogAsync("Отправка сообщения в Rabbit MQ");
        if (!string.IsNullOrEmpty(message))
        {
            await _busService.SendMessageAsync<IBusMessage>(new BusMessage 
            { 
                Content = message, 
                Timestamp = DateTime.UtcNow.ToString("O") 
            });
        }    }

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
