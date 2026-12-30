// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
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
using Takt.Serial.ViewModels;

namespace Takt.Serial.Views;

/// <summary>
/// 语言翻译页。
/// </summary>
/// <remarks>
/// 语言页签需要语言。翻译页签需要翻译。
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
    /// <param name="culture">
    /// 语言管理 ViewModel。
    /// </param>
    /// <param name="translation">
    /// 翻译管理 ViewModel。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(
        TaktCultureManageViewModel culture,
        TaktTranslationManageViewModel translation,
        ITaktRbacService rbac)
    {
        ArgumentNullException.ThrowIfNull(culture);
        ArgumentNullException.ThrowIfNull(translation);
        ArgumentNullException.ThrowIfNull(rbac);

        ucCulture.Attach(culture);
        ucTranslation.Attach(translation);

        var showCulture = rbac.Has(TaktPermCodes.MenuCulture);
        var showTranslation = rbac.Has(TaktPermCodes.MenuTranslation);
        tbiCulture.Visibility = showCulture ? Visibility.Visible : Visibility.Collapsed;
        tbiTranslation.Visibility = showTranslation ? Visibility.Visible : Visibility.Collapsed;
        tabLocale.SelectedItem = showCulture ? tbiCulture : tbiTranslation;
        tabLocale.SelectionChanged -= OnLocaleTabSelectionChanged;
        tabLocale.SelectionChanged += OnLocaleTabSelectionChanged;
    }

    /// <summary>
    /// 首次进入时加载当前可见页签。
    /// </summary>
    public void EnsureLoaded()
    {
        if (tbiCulture.Visibility == Visibility.Visible && ucCulture.ViewModel is not null)
            ucCulture.ViewModel.EnsureLoaded();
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
        ucTranslation.ViewModel.SyncCultures();
    }
}
