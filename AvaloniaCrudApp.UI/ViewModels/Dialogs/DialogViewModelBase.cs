using ReactiveUI;

namespace AvaloniaCrudApp.UI.ViewModels.Dialogs;

public abstract class DialogViewModelBase : ViewModelBase
{
    private string _title;

    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    protected DialogViewModelBase(string title)
    {
        _title = title;
    }
}
