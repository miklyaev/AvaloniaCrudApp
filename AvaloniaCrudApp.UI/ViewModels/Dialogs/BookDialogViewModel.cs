using System.Collections.Generic;
using System.Reactive;
using ReactiveUI;
using DbService.Models;
using System.Threading.Tasks;

namespace AvaloniaCrudApp.UI.ViewModels.Dialogs;

public class BookDialogViewModel : DialogViewModelBase
{
    private string _title;
    private string _pages;
    private TAuthor? _selectedAuthor;
    private IEnumerable<TAuthor> _authors;

    public string BookTitle
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    public string Pages
    {
        get => _pages;
        set => this.RaiseAndSetIfChanged(ref _pages, value);
    }

    public TAuthor? SelectedAuthor
    {
        get => _selectedAuthor;
        set => this.RaiseAndSetIfChanged(ref _selectedAuthor, value);
    }

    public IEnumerable<TAuthor> Authors
    {
        get => _authors;
        set => this.RaiseAndSetIfChanged(ref _authors, value);
    }

    public ReactiveCommand<Unit, TBook?> CloseCommand { get; }
    public ReactiveCommand<Unit, TBook?> CancelCommand { get; }

    public BookDialogViewModel(string title, IEnumerable<TAuthor> authors, TBook? book = null) : base(title)
    {
        _authors = authors;
        _title = book?.Title ?? "";
        _pages = book?.Pages?.ToString() ?? "";
        _selectedAuthor = book?.Author;

        CloseCommand = ReactiveCommand.CreateFromTask<Unit, TBook?>(_ => Close());
        CancelCommand = ReactiveCommand.CreateFromTask<Unit, TBook?>(_ => Task.FromResult<TBook?>(null));
    }

    private Task<TBook?> Close()
    {
        return Task.FromResult(GetResult());
    }

    public TBook? GetResult()
    {
        if (string.IsNullOrWhiteSpace(BookTitle) || SelectedAuthor == null) return null;
        int.TryParse(Pages, out int pages);
        return new TBook 
        { 
            Title = BookTitle, 
            Pages = pages > 0 ? pages : null,
            AuthorId = SelectedAuthor.AuthorId,
            Author = SelectedAuthor
        };
    }
}
