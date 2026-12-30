// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktWorkDirectoryView.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：工作目录页代码隐藏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Serial.ViewModels;
using Takt.Serial.Services;

namespace Takt.Serial.Views;

public sealed partial class TaktWorkDirectoryView : UserControl
{
    /// <summary>
    /// 页面视图模型。
    /// </summary>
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
        if (ViewModel is null || !ViewModel.CanSwitchDirectory)
            return;

        var windowId = XamlRoot.ContentIslandEnvironment.AppWindowId;
        var picked = await TaktDataRootHelper.PickRootAsync(windowId, ViewModel.CurrentRootDirectory);
        if (TaktStringHelper.IsNullOrWhiteSpace(picked))
            return;

        if (!ViewModel.TryApplyDataRoot(picked, out var error))
            ViewModel.ShowScheduleMessage(error);
    }
}
