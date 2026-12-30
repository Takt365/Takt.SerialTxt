// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktSerialReportView.xaml.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表页：挂载 ViewModel。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml.Controls;
using Takt.Serial.ViewModels;

namespace Takt.Serial.Views;

/// <summary>
/// 序号报表页。
/// </summary>
public sealed partial class TaktSerialReportView : UserControl
{
    /// <summary>
    /// 当前 ViewModel。
    /// </summary>
    public TaktSerialReportViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktSerialReportView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定序号报表 ViewModel。
    /// </summary>
    /// <param name="viewModel">
    /// 序号报表 ViewModel。
    /// </param>
    public void Attach(TaktSerialReportViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }
}
