// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktFtpServerView.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：FTP 服务器页代码隐藏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml.Controls;
using Takt.Serial.ViewModels;

namespace Takt.Serial.Views;

public sealed partial class TaktFtpServerView : UserControl
{
    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktSerialViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造 FTP 服务器页。
    /// </summary>
    public TaktFtpServerView()
    {
        InitializeComponent();
        Loaded += OnWaitLoaded;
    }

    /// <summary>
    /// 绑定串口页视图模型。
    /// </summary>
    /// <param name="viewModel">
    /// 串口页视图模型。
    /// </param>
    public void Attach(TaktSerialViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }

    /// <summary>
    /// 载入后把测试按钮接入加载遮罩。
    /// </summary>
    /// <param name="sender">
    /// FTP 页。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnWaitLoaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        => Takt.Serial.Controls.TaktWaitOverlay.Attach(btnTestFtp, () => ViewModel?.TestFtpCommand, "ui.text.loading.status");
}
