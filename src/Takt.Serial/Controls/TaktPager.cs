// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktPager.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：表格分页状态，供分页控件 TaktPagerControl 绑定。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Takt.Serial.Localization;

namespace Takt.Serial.Controls;

/// <summary>
/// 表格分页器。
/// </summary>
/// <remarks>
/// 翻页、页码、跳页由 TaktPagerControl 完成，属性名对齐 WinUI PagerControl。
/// TaktPagerControl.SelectedPageIndex 从 0 起，绑定 <see cref="SelectedPageOffset"/>。
/// </remarks>
public abstract partial class TaktPager : ObservableObject
{
    /// <summary>
    /// 可选每页条数。
    /// </summary>
    public static IReadOnlyList<int> DefaultPageSizes { get; } = [10, 20, 50, 100, 200];

    /// <summary>
    /// 每页条数选项。
    /// </summary>
    public IReadOnlyList<int> PageSizeOptions => DefaultPageSizes;

    /// <summary>
    /// 当前页，从 1 起。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedPageOffset))]
    public partial int PageIndex { get; set; } = 1;

    /// <summary>
    /// 每页条数。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageCount))]
    [NotifyPropertyChangedFor(nameof(PagerSuffixText))]
    [NotifyPropertyChangedFor(nameof(PageSizeChoiceValue))]
    public partial int PageSize { get; set; } = 50;

    /// <summary>
    /// 每页条数下拉的选中值。
    /// </summary>
    /// <remarks>
    /// 供 cmbPageSize.SelectedValue 双向绑定。ComboBox 在选项刷新时会回写空值，空值忽略，避免 Int32 转换失败。
    /// </remarks>
    public int? PageSizeChoiceValue
    {
        get => PageSize;
        set
        {
            if (value is int size && size > 0 && size != PageSize)
                PageSize = size;
        }
    }

    /// <summary>
    /// 总条数。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageCount))]
    [NotifyPropertyChangedFor(nameof(PagerSuffixText))]
    [NotifyPropertyChangedFor(nameof(TotalText))]
    public partial int TotalCount { get; set; } = 0;

    /// <summary>
    /// 总页数，至少为 1。
    /// </summary>
    public int PageCount
    {
        get
        {
            var size = PageSize <= 0 ? 50 : PageSize;
            if (TotalCount <= 0)
                return 1;
            return (int)Math.Ceiling(TotalCount / (double)size);
        }
    }

    /// <summary>
    /// 当前页，从 0 起。
    /// </summary>
    /// <remarks>
    /// 供 TaktPagerControl.SelectedPageIndex 双向绑定。负数忽略。
    /// </remarks>
    public int SelectedPageOffset
    {
        get => PageIndex - 1;
        set
        {
            if (value >= 0)
                PageIndex = value + 1;
        }
    }

    /// <summary>
    /// 每页条数下拉选项。
    /// </summary>
    public ObservableCollection<TaktPageSizeChoice> PageSizeChoices { get; } = [];

    /// <summary>
    /// 构造分页器并在语言切换时刷新分页文案。
    /// </summary>
    protected TaktPager()
    {
        RebuildPageSizeChoices();
        TaktLocalizer.Changed += (_, _) =>
        {
            OnPropertyChanged(nameof(TotalText));
            OnPropertyChanged(nameof(PagerPrefixText));
            OnPropertyChanged(nameof(PagerSuffixText));
            RebuildPageSizeChoices();
        };
    }

    /// <summary>
    /// 总条文案。
    /// </summary>
    public string TotalText
    {
        get
        {
            var text = TaktLocalizer.T("ui.text.totaltotalcountitems.message");
            return text.Replace("{TotalCount}", TotalCount.ToString(), StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// 分页控件页码前缀。
    /// </summary>
    public string PagerPrefixText => TaktLocalizer.T("ui.text.pagerprefix.fragment");

    /// <summary>
    /// 分页控件页码后缀。
    /// </summary>
    /// <remarks>
    /// 含总页数。
    /// </remarks>
    public string PagerSuffixText
        => TaktLocalizer.T("ui.text.pagersuffix.fragment")
            .Replace("{PageCount}", PageCount.ToString(), StringComparison.Ordinal);

    /// <summary>
    /// 页码变更后校正范围并刷新当前页。
    /// </summary>
    /// <param name="value">
    /// 新页码。
    /// </param>
    partial void OnPageIndexChanged(int value)
    {
        if (value < 1)
        {
            PageIndex = 1;
            return;
        }

        if (value > PageCount)
        {
            PageIndex = PageCount;
            return;
        }

        ApplyPage();
    }

    /// <summary>
    /// 每页条数变更后回到第 1 页并刷新。
    /// </summary>
    /// <param name="value">
    /// 新的每页条数。
    /// </param>
    partial void OnPageSizeChanged(int value)
    {
        if (value <= 0)
        {
            PageSize = 50;
            return;
        }

        if (PageIndex != 1)
            PageIndex = 1;
        else
            ApplyPage();
    }

    /// <summary>
    /// 总条数变更后把当前页收回总页数以内。
    /// </summary>
    /// <param name="value">
    /// 新的总条数。
    /// </param>
    partial void OnTotalCountChanged(int value)
    {
        if (PageIndex > PageCount)
            PageIndex = PageCount;
    }

    /// <summary>
    /// 按当前页刷新可见行。
    /// </summary>
    protected abstract void ApplyPage();

    /// <summary>
    /// 数据源变更后复位到第 1 页并刷新分页文案。
    /// </summary>
    protected void ResetToFirstPage()
    {
        if (PageIndex != 1)
            PageIndex = 1;
        else
            ApplyPage();

        OnPropertyChanged(nameof(PageCount));
        OnPropertyChanged(nameof(SelectedPageOffset));
        OnPropertyChanged(nameof(PagerSuffixText));
        OnPropertyChanged(nameof(TotalText));
    }

    /// <summary>
    /// 按当前语言重建每页条数选项。
    /// </summary>
    /// <remarks>
    /// 已有选项时只改文案，不清空集合，避免 ComboBox 把 SelectedValue 写成空。
    /// </remarks>
    private void RebuildPageSizeChoices()
    {
        if (PageSizeChoices.Count == DefaultPageSizes.Count)
        {
            for (var i = 0; i < DefaultPageSizes.Count; i++)
            {
                var size = DefaultPageSizes[i];
                PageSizeChoices[i].Text = TaktLocalizer.T("ui.text.pagesizepagesizeitemspage.message")
                    .Replace("{PageSize}", size.ToString(), StringComparison.Ordinal);
            }
        }
        else
        {
            PageSizeChoices.Clear();
            foreach (var size in DefaultPageSizes)
            {
                var text = TaktLocalizer.T("ui.text.pagesizepagesizeitemspage.message")
                    .Replace("{PageSize}", size.ToString(), StringComparison.Ordinal);
                PageSizeChoices.Add(new TaktPageSizeChoice(size, text));
            }
        }

        OnPropertyChanged(nameof(PageSize));
        OnPropertyChanged(nameof(PageSizeChoiceValue));
    }
}

