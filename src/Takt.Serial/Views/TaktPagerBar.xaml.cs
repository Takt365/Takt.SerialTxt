// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktPagerBar.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：表格统一分页栏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml.Controls;

namespace Takt.Serial.Views;

/// <summary>
/// 表格分页栏。
/// </summary>
/// <remarks>
/// DataContext 绑定到 <see cref="Controls.TaktPager"/>。
/// 翻页、页码、跳页使用 TaktPagerControl。
/// </remarks>
public sealed partial class TaktPagerBar : UserControl
{
    /// <summary>
    /// 构造分页栏。
    /// </summary>
    public TaktPagerBar()
    {
        InitializeComponent();
    }
}
