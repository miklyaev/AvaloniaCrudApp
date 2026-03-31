using System.Collections.ObjectModel;
using ReactiveUI;

namespace AvaloniaCrudApp.UI.ViewModels;

public class TreeViewModel : ViewModelBase
{
    private ObservableCollection<TreeNodeViewModel> _nodes;
    private TreeNodeViewModel? _selectedNode;

    public ObservableCollection<TreeNodeViewModel> Nodes
    {
        get => _nodes;
        set => this.RaiseAndSetIfChanged(ref _nodes, value);
    }

    public TreeNodeViewModel? SelectedNode
    {
        get => _selectedNode;
        set => this.RaiseAndSetIfChanged(ref _selectedNode, value);
    }

    public TreeViewModel()
    {
        var root = new TreeNodeViewModel("Корень")
        {
            Children = new ObservableCollection<TreeNodeViewModel>
            {
                new TreeNodeViewModel("Авторы", "Authors"),
                new TreeNodeViewModel("Книги", "Books")
            }
        };

        _nodes = new ObservableCollection<TreeNodeViewModel> { root };
    }
}
