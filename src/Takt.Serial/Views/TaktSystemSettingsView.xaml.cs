// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktSystemSettingsView.xaml.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：系统设置页：选择器栏切换 FTP 服务器、工作目录、系统参数与密码管理。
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
/// 系统设置页。
/// </summary>
/// <remarks>
/// 使用选择器栏切换 FTP 服务器、工作目录、系统参数与密码管理。
/// 页签按菜单权限显示。
/// </remarks>
public sealed partial class TaktSystemSettingsView : UserControl
{
    /// <summary>
    /// 当前权限服务。
    /// </summary>
    private ITaktRbacService? _rbac;

    /// <summary>
    /// 构造系统设置页。
    /// </summary>
    public TaktSystemSettingsView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定下载视图模型与权限服务。
    /// </summary>
    /// <param name="viewModel">
    /// 下载页视图模型。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(TaktSerialViewModel viewModel, ITaktRbacService rbac)
    {
        _rbac = rbac;
        ucFtp.Attach(viewModel);
        ucDirs.Attach(viewModel);
        ucParams.Attach(viewModel);
        ucPasswords.Attach(rbac);
        ApplyTabPerms();
    }

    /// <summary>
    /// 进入或离开系统设置页。
    /// </summary>
    /// <param name="active">
    /// 显示本页时为 true。
    /// </param>
    public void SetActive(bool active)
    {
        if (active)
            ucParams.ReloadDatabaseSettings();
    }

    /// <summary>
    /// 按菜单权限显示选择器栏页签。
    /// </summary>
    public void ApplyTabPerms()
    {
        if (_rbac is null)
            return;

        tbiFtp.Visibility = CanShowTab(TaktPermCodes.MenuFtp) ? Visibility.Visible : Visibility.Collapsed;
        tbiDirs.Visibility = CanShowTab(TaktPermCodes.MenuDirs) ? Visibility.Visible : Visibility.Collapsed;
        tbiParams.Visibility = CanShowParamsTab() ? Visibility.Visible : Visibility.Collapsed;
        tbiPasswords.Visibility = CanShowTab(TaktPermCodes.MenuPasswords) ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 判断页签是否可见。
    /// </summary>
    /// <param name="menuCode">
    /// 菜单权限编码。
    /// </param>
    /// <returns>
    /// 可见时为 true。
    /// </returns>
    private bool CanShowTab(string menuCode)
    {
        if (_rbac is null)
            return false;
        return _rbac.Has(menuCode);
    }

    /// <summary>
    /// 系统参数页签是否可见。
    /// </summary>
    /// <returns>
    /// 可见时为 true。
    /// </returns>
    private bool CanShowParamsTab()
    {
        return CanShowTab(TaktPermCodes.MenuParams);
    }
}
