using System.Collections.ObjectModel;
using System.Reactive;
using System.Threading.Tasks;
using ReactiveUI;
using AvaloniaCrudApp.UI.ViewModels.Base;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;

namespace AvaloniaCrudApp.UI.ViewModels.Base;

public abstract class EntityViewModelBase<T> : ViewModelBase where T : class
{
    protected readonly IDialogService _dialogService;
    private ObservableCollection<T> _items = new();
    private T? _selectedItem;

    public ObservableCollection<T> Items
    {
        get => _items;
        set => this.RaiseAndSetIfChanged(ref _items, value);
    }

    public T? SelectedItem
    {
        get => _selectedItem;
        set => this.RaiseAndSetIfChanged(ref _selectedItem, value);
    }

    public ReactiveCommand<Unit, Unit> AddCommand { get; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }

    protected EntityViewModelBase(IDialogService dialogService)
    {
        _dialogService = dialogService;

        var canExecute = this.WhenAnyValue(x => x.SelectedItem).Select(x => x != null);

        AddCommand = ReactiveCommand.CreateFromTask(AddAsync);
        EditCommand = ReactiveCommand.CreateFromTask(EditAsync, canExecute);
        DeleteCommand = ReactiveCommand.CreateFromTask(DeleteAsync, canExecute);
    }

    public abstract Task LoadAsync();
    protected abstract Task AddAsync();
    protected abstract Task EditAsync();
    protected abstract Task DeleteAsync();
}
