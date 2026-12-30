// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktHostInfoWindow.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：登录关于窗：仅展示主机摘要，详细清单在系统信息页。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Takt.Serial.ViewModels;
using Takt.Serial.Services;
using Takt.Serial.Localization;

namespace Takt.Serial.Views;

/// <summary>
/// 登录关于窗。
/// </summary>
/// <remarks>
/// 只保留主机摘要卡片。BIOS、进程、服务等详细清单在系统信息页。
/// </remarks>
public sealed partial class TaktHostInfoWindow : Window
{
    /// <summary>
    /// 展示数据（复用登录 VM 快照）。
    /// </summary>
    public TaktLoginViewModel ViewModel { get; }

    /// <summary>
    /// 构造登录关于窗。
    /// </summary>
    /// <param name="viewModel">
    /// 登录视图模型。
    /// </param>
    public TaktHostInfoWindow(TaktLoginViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        TaktThemeHelper.Register(this);
        TaktUiLocalizer.Attach(this);
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(barAppTitle);
        AppWindow.SetIcon("Assets/takt-serial.ico");

        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMinimizable = false;
            presenter.IsMaximizable = false;
            presenter.IsResizable = false;
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 640, 560);
    }
}
