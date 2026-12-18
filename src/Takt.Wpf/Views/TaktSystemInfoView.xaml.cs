using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

public sealed partial class TaktSystemInfoView : UserControl
{
    public TaktSerialViewModel ViewModel { get; private set; } = null!;

    public TaktSystemInfoView()
    {
        InitializeComponent();
    }

    public void Attach(TaktSerialViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }
}
