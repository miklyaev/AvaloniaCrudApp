using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using AvaloniaCrudApp.UI.ViewModels.Base;
using AvaloniaCrudApp.UI.ViewModels.Documents;
using Dock.Model.Controls;
using Dock.Model.Core;
using ReactiveUI;

namespace AvaloniaCrudApp.UI.ViewModels;

public class MainLayoutViewModel : ViewModelBase
{
    private readonly IFactory _factory;
    private readonly IRootDock _layout;
    private readonly TreeViewModel _treeViewModel;
    private readonly Func<string, Task<object>> _contentFactory;

    public IRootDock Layout => _layout;
    public TreeViewModel Tree => _treeViewModel;

    public MainLayoutViewModel(IFactory factory, TreeViewModel treeViewModel, Func<string, Task<object>> contentFactory)
    {
        _factory = factory;
        _treeViewModel = treeViewModel;
        _contentFactory = contentFactory;

        _layout = _factory.CreateLayout() as IRootDock ?? throw new Exception("Failed to create layout");
        _factory.InitLayout(_layout);

        this.WhenAnyValue(x => x.Tree.SelectedNode)
            .Subscribe(async node => await OnNodeSelected(node));
    }

    private async Task OnNodeSelected(TreeNodeViewModel? node)
    {
        if (node?.Tag == null) return;

        var tag = node.Tag.ToString();
        if (string.IsNullOrEmpty(tag)) return;

        // Find existing document dock
        var documentDock = _layout.VisibleDockables?.OfType<IDocumentDock>().FirstOrDefault(x => x.Id == "Documents");
        if (documentDock == null) return;

        var existing = documentDock.VisibleDockables?.FirstOrDefault(x => x.Id == tag);
        if (existing != null)
        {
            documentDock.ActiveDockable = existing;
            return;
        }

        // Create new document
        var content = await _contentFactory(tag);
        var document = new DocumentViewModel(node.Title, content)
        {
            Id = tag,
            Title = node.Title
        };

        _factory.AddDockable(documentDock, (IDockable)document);
        documentDock.ActiveDockable = (IDockable)document;
    }
}
