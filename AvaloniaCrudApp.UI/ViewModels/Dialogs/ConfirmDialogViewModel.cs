using System.Reactive;
using ReactiveUI;

namespace AvaloniaCrudApp.UI.ViewModels.Dialogs;

public class ConfirmDialogViewModel : DialogViewModelBase
{
    private string _message;

    public string Message
    {
        get => _message;
        set => this.RaiseAndSetIfChanged(ref _message, value);
    }

    public ReactiveCommand<bool, bool> CloseCommand { get; }

    public ConfirmDialogViewModel(string title, string message) : base(title)
    {
        _message = message;
        CloseCommand = ReactiveCommand.Create<bool, bool>(result => result);
    }
}
