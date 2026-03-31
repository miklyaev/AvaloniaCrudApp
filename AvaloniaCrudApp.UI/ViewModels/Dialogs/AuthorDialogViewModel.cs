using System.Reactive;
using ReactiveUI;
using DbService.Models;

namespace AvaloniaCrudApp.UI.ViewModels.Dialogs;

public class AuthorDialogViewModel : DialogViewModelBase
{
    private string _name;

    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }

    public ReactiveCommand<TAuthor?, TAuthor?> CloseCommand { get; }

    public AuthorDialogViewModel(string title, TAuthor? author = null) : base(title)
    {
        _name = author?.Name ?? "";
        
        CloseCommand = ReactiveCommand.Create<TAuthor?, TAuthor?>(result => result);
    }

    public TAuthor? GetResult()
    {
        if (string.IsNullOrWhiteSpace(Name)) return null;
        return new TAuthor { Name = Name };
    }
}
