// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktSystemLogView.xaml.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：系统日志页。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Models.Constants;
using Takt.Services.Interfaces.Auth;
using Takt.Serial.ViewModels;

namespace Takt.Serial.Views;

/// <summary>
/// 系统日志页。
/// </summary>
public sealed partial class TaktSystemLogView : UserControl
{
    /// <summary>
    /// 当前 ViewModel。
    /// </summary>
    public TaktSystemLogViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 当前权限服务。
    /// </summary>
    private ITaktRbacService? _rbac;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktSystemLogView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定系统日志 ViewModel。
    /// </summary>
    /// <param name="viewModel">
    /// 系统日志 ViewModel。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(TaktSystemLogViewModel viewModel, ITaktRbacService rbac)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        _rbac = rbac;
        ApplyTabPerms();
    }

    /// <summary>
    /// 按子菜单权限显示系统日志页签。
    /// </summary>
    public void ApplyTabPerms()
    {
        if (_rbac is null)
            return;

        tbiLoginLog.Visibility = _rbac.Has(TaktPermCodes.MenuLogLogin) ? Visibility.Visible : Visibility.Collapsed;
        tbiOperLog.Visibility = _rbac.Has(TaktPermCodes.MenuLogOper) ? Visibility.Visible : Visibility.Collapsed;
        tbiFileLog.Visibility = _rbac.Has(TaktPermCodes.MenuLogFile) ? Visibility.Visible : Visibility.Collapsed;
        tbiRunLog.Visibility = _rbac.Has(TaktPermCodes.MenuLogRun) ? Visibility.Visible : Visibility.Collapsed;
    }
}
