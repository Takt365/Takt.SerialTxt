// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktCopyrightFooter.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：版权与版本页脚代码隐藏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.Composition;
using Takt.Wpf.Localization;

namespace Takt.Wpf.Views;

/// <summary>
/// 统一页脚：版权居中，版本靠右。
/// </summary>
public sealed partial class TaktCopyrightFooter : UserControl
{
    /// <summary>
    /// 构造函数；写入程序集版权与版本文案。
    /// </summary>
    public TaktCopyrightFooter()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        ApplyText();
    }

    /// <summary>
    /// 加载后按当前语言刷新页脚。
    /// </summary>
    /// <param name="sender">
    /// 页脚控件。
    /// </param>
    /// <param name="e">
    /// 路由事件参数。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        TaktLocalizer.Changed -= OnLanguageChanged;
        TaktLocalizer.Changed += OnLanguageChanged;
        ApplyText();
    }

    /// <summary>
    /// 卸载时取消语言刷新。
    /// </summary>
    /// <param name="sender">
    /// 页脚控件。
    /// </param>
    /// <param name="e">
    /// 路由事件参数。
    /// </param>
    private void OnUnloaded(object sender, RoutedEventArgs e)
        => TaktLocalizer.Changed -= OnLanguageChanged;

    /// <summary>
    /// 语言切换后刷新页脚文案。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnLanguageChanged(object? sender, EventArgs e)
        => ApplyText();

    /// <summary>
    /// 按当前语言写入版权与版本。
    /// </summary>
    private void ApplyText()
    {
        tbCopyright.Text = TaktLocalizer
            .T("ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message")
            .Replace("{DateTime.Now:yyyy}", DateTime.Now.Year.ToString(), StringComparison.Ordinal);
        tbVersion.Text = TaktLocalizer.Format("ui.text.versionversion.message", "Version", TaktAppCopyright.Version);
    }
}
