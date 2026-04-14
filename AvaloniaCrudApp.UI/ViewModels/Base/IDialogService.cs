using System.Collections.Generic;
using System.Threading.Tasks;
using DbService.Models;

namespace AvaloniaCrudApp.UI.ViewModels.Base;

public interface IDialogService
{
    Task<bool> ShowConfirmDialogAsync(string title, string message);
    Task<T?> ShowEditDialogAsync<T>(string title, T entity) where T : class;
    Task<TBook?> ShowBookEditDialogAsync(string title, IEnumerable<TAuthor> authors, TBook? book = null);
    Task<string?> ShowRabbitMqMessageDialogAsync(string title);
}
