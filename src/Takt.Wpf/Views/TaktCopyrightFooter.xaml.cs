using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.Helpers;

namespace Takt.Wpf.Views;

public sealed partial class TaktCopyrightFooter : UserControl
{
    public TaktCopyrightFooter()
    {
        InitializeComponent();
        CopyrightTextBlock.Text = TaktAppCopyright.Text;
        VersionTextBlock.Text = TaktAppCopyright.VersionText;
    }
}
