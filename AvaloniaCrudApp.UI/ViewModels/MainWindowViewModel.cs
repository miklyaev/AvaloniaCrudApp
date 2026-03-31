using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using DbService.Models;
using DbService.Repositories;
using ReactiveUI;
using Avalonia.Threading;

namespace AvaloniaCrudApp.UI.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly MainLayoutViewModel _mainLayout;
        private readonly MenuViewModel _menu;

        public MainLayoutViewModel MainLayout => _mainLayout;
        public MenuViewModel Menu => _menu;

        public MainWindowViewModel(MainLayoutViewModel mainLayout, MenuViewModel menu)
        {
            _mainLayout = mainLayout;
            _menu = menu;
        }
    }
}
