using System.Collections.ObjectModel;
using System.Threading.Tasks;
using AvaloniaCrudApp.UI.ViewModels.Base;
using DbService.Models;
using DbService.Repositories;
using System.Collections.Generic;

namespace AvaloniaCrudApp.UI.ViewModels;

public class BooksViewModel : EntityViewModelBase<TBook>
{
    private readonly BookRepository _repository;
    private readonly AuthorRepository _authorRepository;

    public BooksViewModel(BookRepository repository, AuthorRepository authorRepository, IDialogService dialogService) : base(dialogService)
    {
        _repository = repository;
        _authorRepository = authorRepository;
    }

    public override async Task LoadAsync()
    {
        var books = await _repository.GetAllAsync();
        Items = new ObservableCollection<TBook>(books);
    }

    protected override async Task AddAsync()
    {
        var authors = await _authorRepository.GetAllAsync();
        var result = await _dialogService.ShowBookEditDialogAsync("Добавить книгу", authors);
        if (result != null)
        {
            await _repository.AddAsync(result);
            await LoadAsync();
        }
    }

    protected override async Task EditAsync()
    {
        if (SelectedItem == null) return;
        var authors = await _authorRepository.GetAllAsync();
        var result = await _dialogService.ShowBookEditDialogAsync("Редактировать книгу", authors, SelectedItem);
        if (result != null)
        {
            SelectedItem.Title = result.Title;
            SelectedItem.Pages = result.Pages;
            SelectedItem.AuthorId = result.AuthorId;
            SelectedItem.Author = result.Author;
            await _repository.UpdateAsync(SelectedItem);
            await LoadAsync();
        }
    }

    protected override async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        var confirm = await _dialogService.ShowConfirmDialogAsync("Удаление", $"Вы действительно хотите удалить книгу '{SelectedItem.Title}'?");
        if (confirm)
        {
            await _repository.DeleteAsync(SelectedItem.BookId);
            await LoadAsync();
        }
    }
}
