// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktPermView.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：身份认证页：系统用户、系统菜单、系统角色、用户角色与角色菜单的工具栏与操作列。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Services.Interfaces.Auth;
using Takt.Serial.ViewModels;

namespace Takt.Serial.Views;

/// <summary>
/// 权限管理页。
/// </summary>
public sealed partial class TaktPermView : UserControl
{
    /// <summary>
    /// 绑定的 ViewModel。
    /// </summary>
    public TaktPermViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 当前权限服务。
    /// </summary>
    private ITaktRbacService? _rbac;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktPermView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定权限 ViewModel。
    /// </summary>
    /// <param name="viewModel">
    /// 权限管理 ViewModel。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(TaktPermViewModel viewModel, ITaktRbacService rbac)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        _rbac = rbac;
        ApplyTabPerms();
    }

    /// <summary>
    /// 按子菜单权限显示身份认证页签。
    /// </summary>
    public void ApplyTabPerms()
    {
        if (_rbac is null)
            return;

        tbiUsers.Visibility = _rbac.Has(TaktPermCodes.MenuUser) ? Visibility.Visible : Visibility.Collapsed;
        tbiCatalog.Visibility = _rbac.Has(TaktPermCodes.MenuCatalog) ? Visibility.Visible : Visibility.Collapsed;
        tbiRoles.Visibility = _rbac.Has(TaktPermCodes.MenuRole) ? Visibility.Visible : Visibility.Collapsed;
        tbiUserRoles.Visibility = _rbac.Has(TaktPermCodes.MenuUserRole) ? Visibility.Visible : Visibility.Collapsed;
        tbiGrants.Visibility = _rbac.Has(TaktPermCodes.MenuRoleMenu) ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 编辑用户并弹出录入窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditUserClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtUserDto row })
            await ViewModel.EditUserAsync(row);
    }

    /// <summary>
    /// 删除用户并弹出确认窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteUserClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.UserSelectedCount > 1)
        {
            if (ViewModel.DeleteSelectedUserCommand.CanExecute(null))
                await ViewModel.DeleteSelectedUserCommand.ExecuteAsync(null);
            return;
        }

        if (sender is FrameworkElement { DataContext: TaktSerialTxtUserDto row })
            await ViewModel.DeleteUserAsync(row);
    }

    /// <summary>
    /// 为用户分配角色并弹出录入窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnAssignUserRoleClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtUserDto row })
            await ViewModel.AssignUserRoleAsync(row);
    }

    /// <summary>
    /// 编辑角色并弹出录入窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditRoleClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtRoleDto row })
            await ViewModel.EditRoleAsync(row);
    }

    /// <summary>
    /// 删除角色并弹出确认窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteRoleClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.RoleSelectedCount > 1)
        {
            if (ViewModel.DeleteSelectedRoleCommand.CanExecute(null))
                await ViewModel.DeleteSelectedRoleCommand.ExecuteAsync(null);
            return;
        }

        if (sender is FrameworkElement { DataContext: TaktSerialTxtRoleDto row })
            await ViewModel.DeleteRoleAsync(row);
    }

    /// <summary>
    /// 为角色分配用户并弹出录入窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnAssignRoleUserClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtRoleDto row })
            await ViewModel.AssignRoleUserAsync(row);
    }

    /// <summary>
    /// 打开该角色的角色菜单页。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnViewRoleGrantsClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtRoleDto row })
        {
            ViewModel.PickRole(row);
            ViewModel.OpenRoleGrants();
            tabPerm.SelectedItem = tbiGrants;
        }
    }

    /// <summary>
    /// 编辑权限并弹出录入窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditCatalogClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtMenuDto row })
            await ViewModel.EditCatalogAsync(row);
    }

    /// <summary>
    /// 删除权限并弹出确认窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteCatalogClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.CatalogSelectedCount > 1)
        {
            if (ViewModel.DeleteSelectedCatalogCommand.CanExecute(null))
                await ViewModel.DeleteSelectedCatalogCommand.ExecuteAsync(null);
            return;
        }

        if (sender is FrameworkElement { DataContext: TaktSerialTxtMenuDto row })
            await ViewModel.DeleteCatalogAsync(row);
    }

    /// <summary>
    /// 编辑角色用户并弹出录入窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditUserRoleClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtUserRoleDto row })
            await ViewModel.EditUserRoleAsync(row);
    }

    /// <summary>
    /// 删除角色用户并弹出确认窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteUserRoleClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.UserRoleSelectedCount > 1)
        {
            if (ViewModel.DeleteSelectedUserRoleCommand.CanExecute(null))
                await ViewModel.DeleteSelectedUserRoleCommand.ExecuteAsync(null);
            return;
        }

        if (sender is FrameworkElement { DataContext: TaktSerialTxtUserRoleDto row })
            await ViewModel.DeleteUserRoleAsync(row);
    }

    /// <summary>
    /// 编辑角色菜单并弹出录入窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditGrantClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtRoleMenuDto row })
            await ViewModel.EditGrantAsync(row);
    }

    /// <summary>
    /// 删除角色菜单并弹出确认窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteGrantClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.GrantSelectedCount > 1)
        {
            if (ViewModel.DeleteSelectedGrantCommand.CanExecute(null))
                await ViewModel.DeleteSelectedGrantCommand.ExecuteAsync(null);
            return;
        }

        if (sender is FrameworkElement { DataContext: TaktSerialTxtRoleMenuDto row })
            await ViewModel.DeleteGrantAsync(row);
    }

    /// <summary>
    /// 分配角色菜单并弹出录入窗。
    /// </summary>
    /// <param name="sender">
    /// 按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnAssignGrantClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtRoleMenuDto row })
            await ViewModel.AssignGrantAsync(row);
    }
}
