// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktCultureManageView.xaml.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：语言管理页：挂载 ViewModel，操作列编辑与删除。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Serial.ViewModels;

namespace Takt.Serial.Views;

/// <summary>
/// 语言管理页。
/// </summary>
public sealed partial class TaktCultureManageView : UserControl
{
    /// <summary>
    /// 绑定的 ViewModel。
    /// </summary>
    public TaktCultureManageViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktCultureManageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定语言管理 ViewModel。
    /// </summary>
    /// <param name="viewModel">
    /// 语言管理 ViewModel。
    /// </param>
    public void Attach(TaktCultureManageViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }

    /// <summary>
    /// 操作列编辑语言。
    /// </summary>
    /// <param name="sender">
    /// 编辑按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktSerialTxtCultureDto row })
            await ViewModel.EditAsync(row);
    }

    /// <summary>
    /// 操作列删除语言。
    /// </summary>
    /// <param name="sender">
    /// 删除按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedCount > 1)
        {
            if (ViewModel.DeleteSelectedCommand.CanExecute(null))
                await ViewModel.DeleteSelectedCommand.ExecuteAsync(null);
            return;
        }

        if (sender is FrameworkElement { DataContext: TaktSerialTxtCultureDto row })
            await ViewModel.DeleteAsync(row);
    }
}
