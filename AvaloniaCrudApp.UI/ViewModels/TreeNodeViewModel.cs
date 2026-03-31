using System.Collections.ObjectModel;
using ReactiveUI;

namespace AvaloniaCrudApp.UI.ViewModels;

public class TreeNodeViewModel : ViewModelBase
{
    private string _title;
    private ObservableCollection<TreeNodeViewModel>? _children;
    private object? _tag;

    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    public ObservableCollection<TreeNodeViewModel>? Children
    {
        get => _children;
        set => this.RaiseAndSetIfChanged(ref _children, value);
    }

    public object? Tag
    {
        get => _tag;
        set => this.RaiseAndSetIfChanged(ref _tag, value);
    }

    public TreeNodeViewModel(string title, object? tag = null)
    {
        _title = title;
        _tag = tag;
    }
}
