using ReactiveUI;
using System.Reactive;

namespace AvaloniaCrudApp.UI.ViewModels.Dialogs;

public class RabbitMqMessageDialogViewModel : DialogViewModelBase
{
    private string _message = string.Empty;

    public string Message
    {
        get => _message;
        set => this.RaiseAndSetIfChanged(ref _message, value);
    }

    public ReactiveCommand<Unit, string?> SendCommand { get; }
    public ReactiveCommand<Unit, string?> CancelCommand { get; }

    public RabbitMqMessageDialogViewModel(string title) : base(title)
    {
        SendCommand = ReactiveCommand.Create(() => (string?)Message);
        CancelCommand = ReactiveCommand.Create(() => (string?)null);
    }
}
