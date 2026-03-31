using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaCrudApp.UI.Views.Base;

public partial class EntityViewBase : UserControl
{
    public EntityViewBase()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
