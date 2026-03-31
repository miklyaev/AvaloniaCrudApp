using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaCrudApp.UI.Views.Base;

namespace AvaloniaCrudApp.UI.Views;

public partial class BooksView : EntityViewBase
{
    public BooksView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
