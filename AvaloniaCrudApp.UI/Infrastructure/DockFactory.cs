using System;
using System.Collections.Generic;
using AvaloniaCrudApp.UI.ViewModels.Documents;
using Dock.Avalonia.Controls;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.ReactiveUI;
using Dock.Model.ReactiveUI.Controls;

namespace AvaloniaCrudApp.UI.Infrastructure;

public class DockFactory : Factory
{
    private readonly object _context;

    public DockFactory(object context)
    {
        _context = context;
    }

    public override IRootDock CreateLayout()
    {
        var documentDock = new DocumentDock
        {
            Id = "Documents",
            Title = "Documents",
            Proportion = double.NaN,
            IsCollapsable = false,
            VisibleDockables = CreateList<IDockable>()
        };

        var mainLayout = new RootDock
        {
            Id = "Main",
            Title = "Main",
            ActiveDockable = documentDock,
            VisibleDockables = CreateList<IDockable>(documentDock)
        };

        return mainLayout;
    }

    public override void InitLayout(IDockable layout)
    {
        this.ContextLocator = new Dictionary<string, Func<object?>>
        {
            [layout.Id] = () => _context,
            ["Documents"] = () => _context,
            ["Main"] = () => _context
        };

        this.HostWindowLocator = new Dictionary<string, Func<IHostWindow?>>
        {
            [nameof(IDockWindow)] = () => new HostWindow()
        };

        base.InitLayout(layout);
    }
}
