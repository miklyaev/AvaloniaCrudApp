using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaCrudApp.UI.Views.Base;

namespace AvaloniaCrudApp.UI.Views;

public partial class AuthorsView : EntityViewBase
{
    public AuthorsView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
