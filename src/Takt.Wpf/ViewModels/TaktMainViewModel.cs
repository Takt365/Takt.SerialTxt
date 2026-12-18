using CommunityToolkit.Mvvm.ComponentModel;
using Takt.Wpf.Helpers;
using Takt.Wpf.Services;

namespace Takt.Wpf.ViewModels;

public partial class TaktMainViewModel : ObservableObject
{
    public TaktSerialViewModel Download { get; }

    [ObservableProperty]
    public partial string ExecutionStatusText { get; set; } = "就绪";

    [ObservableProperty]
    public partial string ExecutionStatusDetailText { get; set; } = "就绪";

    public string CopyrightText { get; } = TaktAppCopyright.Text;

    public string VersionText { get; } = TaktAppCopyright.VersionText;

    public TaktMainViewModel(TaktSerialViewModel download, ITaktAppStatusService appStatus)
    {
        Download = download;
        appStatus.Changed += (_, _) => ApplyStatus(appStatus);
        appStatus.Set("就绪");
        ApplyStatus(appStatus);
    }

    private void ApplyStatus(ITaktAppStatusService appStatus)
    {
        ExecutionStatusText = TaktAppStatusService.TruncateForStatusBar(appStatus.Message);
        ExecutionStatusDetailText = appStatus.DetailMessage;
    }
}
