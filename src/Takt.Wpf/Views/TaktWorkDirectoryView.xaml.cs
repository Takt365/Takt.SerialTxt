using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.Helpers;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

public sealed partial class TaktWorkDirectoryView : UserControl
{
    public TaktSerialViewModel ViewModel { get; private set; } = null!;

    public TaktWorkDirectoryView()
    {
        InitializeComponent();
    }

    public void Attach(TaktSerialViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }

    private async void OnSwitchDirectoryClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanManualOrTest)
            return;

        var windowId = XamlRoot.ContentIslandEnvironment.AppWindowId;
        var picked = await TaktDataRootHelper.PickRootAsync(windowId, ViewModel.CurrentRootDirectory);
        if (string.IsNullOrWhiteSpace(picked))
            return;

        if (!ViewModel.TryApplyDataRoot(picked, out var error))
            ViewModel.ShowScheduleMessage(error);
    }
}
