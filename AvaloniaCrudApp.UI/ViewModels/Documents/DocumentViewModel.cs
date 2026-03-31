using ReactiveUI;
using Dock.Model.ReactiveUI.Controls;

namespace AvaloniaCrudApp.UI.ViewModels.Documents;

public class DocumentViewModel : Document
{
    private object _content;

    public object Content
    {
        get => _content;
        set => this.RaiseAndSetIfChanged(ref _content, value);
    }

    public DocumentViewModel(string title, object content)
    {
        Title = title;
        _content = content;
    }
}
