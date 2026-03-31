using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AvaloniaCrudApp.UI.ViewModels.Base;
using DbService.Models;
using DbService.Repositories;
using System.Collections.Generic;

namespace AvaloniaCrudApp.UI.ViewModels;

public class AuthorsViewModel : EntityViewModelBase<TAuthor>
{
    private readonly AuthorRepository _repository;

    public AuthorsViewModel(AuthorRepository repository, IDialogService dialogService) : base(dialogService)
    {
        _repository = repository;
    }

    public override async Task LoadAsync()
    {
        var authors = await _repository.GetAllAsync();
        Items = new ObservableCollection<TAuthor>(authors);
    }

    protected override async Task AddAsync()
    {
        var result = await _dialogService.ShowEditDialogAsync("Добавить автора", new TAuthor());
        if (result != null)
        {
            await _repository.AddAsync(result);
            await LoadAsync();
        }
    }

    protected override async Task EditAsync()
    {
        if (SelectedItem == null) return;
        var result = await _dialogService.ShowEditDialogAsync("Редактировать автора", SelectedItem);
        if (result != null)
        {
            SelectedItem.Name = result.Name;
            await _repository.UpdateAsync(SelectedItem);
            await LoadAsync();
        }
    }

    protected override async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        var confirm = await _dialogService.ShowConfirmDialogAsync("Удаление", $"Вы действительно хотите удалить автора '{SelectedItem.Name}'?");
        if (confirm)
        {
            await _repository.DeleteAsync(SelectedItem.AuthorId);
            await LoadAsync();
        }
    }
}
