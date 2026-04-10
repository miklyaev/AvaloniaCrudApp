using System.Reactive;
using ReactiveUI;
using DbService.Models;
using System.Threading.Tasks;

namespace AvaloniaCrudApp.UI.ViewModels.Dialogs;

public class AuthorDialogViewModel : DialogViewModelBase
{
    private string _name;

    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }

    // Changed command to be parameterless (Unit) so it doesn't require the view to pass a TAuthor
    public ReactiveCommand<Unit, TAuthor?> CloseCommand { get; }
    public ReactiveCommand<Unit, TAuthor?> CancelCommand { get; }

    public AuthorDialogViewModel(string title, TAuthor? author = null) : base(title)
    {
        _name = author?.Name ?? "";

        // Use a parameterless command; the command will build the result from the current VM state
        CloseCommand = ReactiveCommand.CreateFromTask<Unit, TAuthor?>(_ => Close());
        CancelCommand = ReactiveCommand.CreateFromTask<Unit, TAuthor?>(_ => Task.FromResult<TAuthor?>(null));
    }

    private Task<TAuthor?> Close()
    {
        return Task.FromResult(GetResult());
    }

    public TAuthor? GetResult()
    {
        if (string.IsNullOrWhiteSpace(Name)) return null;
        return new TAuthor { Name = Name };
    }
}
