using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using DbService.Models;
using DbService.Repositories;

namespace AvaloniaCrudApp.UI.Services;

public class ImportExportService : IImportExportService
{
    private readonly AuthorRepository _authorRepository;
    private readonly BookRepository _bookRepository;

    public ImportExportService(AuthorRepository authorRepository, BookRepository bookRepository)
    {
        _authorRepository = authorRepository;
        _bookRepository = bookRepository;
    }

    private IStorageProvider? GetStorageProvider()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow?.StorageProvider;
        }
        return null;
    }

    public async Task ExportAsync()
    {
        var storage = GetStorageProvider();
        if (storage == null) return;

        var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Экспорт данных",
            FileTypeChoices = new[] { new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } } },
            DefaultExtension = "json"
        });

        if (file == null) return;

        var authors = await _authorRepository.GetAllAsync();
        var books = await _bookRepository.GetAllAsync();

        var data = new { Authors = authors, Books = books };
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

        await using var stream = await file.OpenWriteAsync();
        await using var writer = new StreamWriter(stream);
        await writer.WriteAsync(json);
    }

    public async Task ImportAsync()
    {
        var storage = GetStorageProvider();
        if (storage == null) return;

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Импорт данных",
            FileTypeFilter = new[] { new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } } },
            AllowMultiple = false
        });

        if (files.Count == 0) return;

        await using var stream = await files[0].OpenReadAsync();
        using var reader = new StreamReader(stream);
        var json = await reader.ReadToEndAsync();

        var data = JsonSerializer.Deserialize<ImportData>(json);
        if (data == null) return;

        if (data.Authors != null)
        {
            foreach (var author in data.Authors)
            {
                await _authorRepository.AddAsync(author);
            }
        }

        if (data.Books != null)
        {
            foreach (var book in data.Books)
            {
                await _bookRepository.AddAsync(book);
            }
        }
    }

    private class ImportData
    {
        public List<TAuthor>? Authors { get; set; }
        public List<TBook>? Books { get; set; }
    }
}
