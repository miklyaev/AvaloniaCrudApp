using System.Threading.Tasks;

namespace AvaloniaCrudApp.UI.Services;

public interface IImportExportService
{
    Task ImportAsync();
    Task ExportAsync();
}
