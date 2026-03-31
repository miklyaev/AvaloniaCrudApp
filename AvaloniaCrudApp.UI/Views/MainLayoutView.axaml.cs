using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaCrudApp.UI.Views;

public partial class MainLayoutView : UserControl
{
    public MainLayoutView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
