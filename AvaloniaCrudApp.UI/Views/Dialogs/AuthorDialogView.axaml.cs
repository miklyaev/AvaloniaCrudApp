using System;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using AvaloniaCrudApp.UI.ViewModels.Dialogs;
using ReactiveUI;

namespace AvaloniaCrudApp.UI.Views.Dialogs;

public partial class AuthorDialogView : ReactiveWindow<AuthorDialogViewModel>
{
    public AuthorDialogView()
    {
        InitializeComponent();
        this.WhenActivated(d =>
        {
            d(ViewModel!.CloseCommand.Subscribe(result => Close((object?)result)));
            d(ViewModel!.CancelCommand.Subscribe(result => Close((object?)result)));
        });
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
