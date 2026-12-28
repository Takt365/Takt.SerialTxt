// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktLocaleManageView.xaml.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：语言翻译页：挂载语言与翻译两个页签。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Models.Constants;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

/// <summary>
/// 语言翻译页。
/// </summary>
/// <remarks>
/// 语言页签需要菜单-语言。翻译页签需要菜单-翻译。
/// </remarks>
public sealed partial class TaktLocaleManageView : UserControl
{
    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktLocaleManageView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定语言与翻译 ViewModel，并按菜单权限显示页签。
    /// </summary>
    /// <param name="language">
    /// 语言管理 ViewModel。
    /// </param>
    /// <param name="translation">
    /// 翻译管理 ViewModel。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(
        TaktLanguageManageViewModel language,
        TaktTranslationManageViewModel translation,
        ITaktRbacService rbac)
    {
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(translation);
        ArgumentNullException.ThrowIfNull(rbac);

        ucLanguage.Attach(language);
        ucTranslation.Attach(translation);

        var showLanguage = rbac.Has(TaktPermCodes.MenuLanguage);
        var showTranslation = rbac.Has(TaktPermCodes.MenuTranslation);
        tbiLanguage.Visibility = showLanguage ? Visibility.Visible : Visibility.Collapsed;
        tbiTranslation.Visibility = showTranslation ? Visibility.Visible : Visibility.Collapsed;
        tabLocale.SelectedItem = showLanguage ? tbiLanguage : tbiTranslation;
        tabLocale.SelectionChanged -= OnLocaleTabSelectionChanged;
        tabLocale.SelectionChanged += OnLocaleTabSelectionChanged;
    }

    /// <summary>
    /// 首次进入时加载当前可见页签。
    /// </summary>
    public void EnsureLoaded()
    {
        if (tbiLanguage.Visibility == Visibility.Visible && ucLanguage.ViewModel is not null)
            ucLanguage.ViewModel.EnsureLoaded();
        if (tbiTranslation.Visibility == Visibility.Visible && ucTranslation.ViewModel is not null)
            ucTranslation.ViewModel.EnsureLoaded();
    }

    /// <summary>
    /// 切到翻译页签时同步语言列。
    /// </summary>
    /// <param name="sender">
    /// 页签。
    /// </param>
    /// <param name="e">
    /// 选择变更。
    /// </param>
    private void OnLocaleTabSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(tabLocale.SelectedItem, tbiTranslation) || ucTranslation.ViewModel is null)
            return;
        ucTranslation.ViewModel.SyncLanguages();
    }
}
