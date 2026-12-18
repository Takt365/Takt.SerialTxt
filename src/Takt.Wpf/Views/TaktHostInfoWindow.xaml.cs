// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktHostInfoWindow.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：计算机信息弹窗（WinUI Gallery：Mica + TitleBar）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Takt.Wpf.Helpers;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

/// <summary>
/// 计算机信息窗体。
/// </summary>
public sealed partial class TaktHostInfoWindow : Window
{
    /// <summary>
    /// 展示数据（复用登录 VM 快照）。
    /// </summary>
    public TaktLoginViewModel ViewModel { get; }

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktHostInfoWindow(TaktLoginViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        TaktThemeHelper.Register(this);
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon("Assets/takt-serial.ico");

        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMinimizable = false;
            presenter.IsMaximizable = false;
            presenter.IsResizable = false;
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 520, 480);
    }
}
