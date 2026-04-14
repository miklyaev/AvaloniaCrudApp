using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;
using AvaloniaCrudApp.UI.ViewModels.Dialogs;
using ReactiveUI;
using System;

namespace AvaloniaCrudApp.UI.Views.Dialogs;

public partial class RabbitMqMessageDialogView : ReactiveWindow<RabbitMqMessageDialogViewModel>
{
    public RabbitMqMessageDialogView()
    {
        InitializeComponent();
        this.WhenActivated(d =>
        {
            d(ViewModel!.SendCommand.Subscribe(Close));
            d(ViewModel!.CancelCommand.Subscribe(Close));
        });
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
