// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktSystemInfoView.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：系统信息页：采集当前主机使用率、程序、主机与设备清单。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.Specialized;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.Controls;
using Takt.Serial.Services;
using Takt.Serial.ViewModels;
using Takt.Serial.Localization;

namespace Takt.Serial.Views;

/// <summary>
/// 系统信息页。
/// </summary>
/// <remarks>
/// 只展示当前 HOST 信息，不包含数据库或 ACE。
/// </remarks>
public sealed partial class TaktSystemInfoView : UserControl
{
    /// <summary>
    /// 使用率刷新间隔。
    /// </summary>
    private static readonly TimeSpan UsageInterval = TimeSpan.FromSeconds(2);

    /// <summary>
    /// 页面停留期间的使用率定时器。
    /// </summary>
    private readonly DispatcherTimer _usageTimer = new();

    /// <summary>
    /// 页面是否处于显示状态。
    /// </summary>
    private bool _active;

    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktSystemInfoViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 硬盘表声明的列最小宽度。
    /// </summary>
    private readonly Dictionary<DataGridColumn, double> _diskMinWidths = [];

    /// <summary>
    /// 显卡表声明的列最小宽度。
    /// </summary>
    private readonly Dictionary<DataGridColumn, double> _gpuMinWidths = [];

    /// <summary>
    /// 打印机表声明的列最小宽度。
    /// </summary>
    private readonly Dictionary<DataGridColumn, double> _printerMinWidths = [];

    /// <summary>
    /// 正在适配设备表，避免尺寸变化重入。
    /// </summary>
    private bool _fittingDeviceGrids;

    /// <summary>
    /// 构造系统信息页。
    /// </summary>
    public TaktSystemInfoView()
    {
        var host = TaktApp.Services.GetRequiredService<ITaktHostInfoService>();
        var rbac = TaktApp.Services.GetRequiredService<ITaktRbacService>();
        var appStatus = TaktApp.Services.GetRequiredService<ITaktAppStatusService>();
        ViewModel = new TaktSystemInfoViewModel(host, rbac, appStatus);
        InitializeComponent();
        DataContext = ViewModel;
        Loaded += OnWaitLoaded;
        ViewModel.DiskRows.CollectionChanged += OnDeviceRowsChanged;
        ViewModel.GpuRows.CollectionChanged += OnDeviceRowsChanged;
        ViewModel.PrinterRows.CollectionChanged += OnDeviceRowsChanged;
        _usageTimer.Interval = UsageInterval;
        _usageTimer.Tick += OnUsageTick;
    }

    /// <summary>
    /// 载入后把刷新按钮接入加载遮罩。
    /// </summary>
    /// <param name="sender">
    /// 系统信息页。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnWaitLoaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Takt.Serial.Controls.TaktWaitOverlay.Attach(btnRefresh, () => ViewModel.RefreshCommand, "ui.text.loading.status");
        FitDeviceGrids();
    }

    /// <summary>
    /// 进入或离开系统信息页。
    /// </summary>
    /// <param name="active">
    /// 显示本页时为 true。
    /// </param>
    public void SetActive(bool active)
    {
        if (_active == active)
            return;

        _active = active;
        if (active)
        {
            TaktLocalizer.Changed += OnCultureChanged;
            Takt.Serial.Controls.TaktWaitOverlay.DeferLoad(this, () => ViewModel.LoadPageAsync());
            _usageTimer.Start();
            return;
        }

        _usageTimer.Stop();
        TaktLocalizer.Changed -= OnCultureChanged;
    }

    /// <summary>
    /// 定时刷新使用率。
    /// </summary>
    /// <param name="sender">
    /// 定时器。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnUsageTick(object? sender, object e)
    {
        if (_active)
            _ = ViewModel.RefreshUsageAsync();
    }

    /// <summary>
    /// 语言切换后重绘系统信息文案。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnCultureChanged(object? sender, EventArgs e)
    {
        ViewModel.Relocalize();
        FitDeviceGrids();
    }

    /// <summary>
    /// 设备行变化后重新适配列宽。
    /// </summary>
    /// <param name="sender">
    /// 设备行集合。
    /// </param>
    /// <param name="e">
    /// 集合变更。
    /// </param>
    private void OnDeviceRowsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => FitDeviceGrids();

    /// <summary>
    /// 设备表尺寸变化后按视口重新分配列宽。
    /// </summary>
    /// <param name="sender">
    /// 设备表。
    /// </param>
    /// <param name="e">
    /// 尺寸变更。
    /// </param>
    private void OnDeviceGridSizeChanged(object sender, SizeChangedEventArgs e)
        => FitDeviceGrids();

    /// <summary>
    /// 设备行加载后裁切单元格溢出文本。
    /// </summary>
    /// <param name="sender">
    /// 设备表。
    /// </param>
    /// <param name="e">
    /// 行参数。
    /// </param>
    private void OnDeviceGridLoadingRow(object? sender, DataGridRowEventArgs e)
        => TaktDataGridColumnFit.ApplyRowOverflow(e.Row);

    /// <summary>
    /// 设备表布局后裁切列头溢出文本。
    /// </summary>
    /// <param name="sender">
    /// 设备表。
    /// </param>
    /// <param name="e">
    /// 布局事件。
    /// </param>
    private void OnDeviceGridLayoutUpdated(object? sender, object e)
    {
        if (_fittingDeviceGrids)
            return;
        if (sender is DataGrid grid)
            TaktDataGridColumnFit.ApplyHeaderChrome(grid);
    }

    /// <summary>
    /// 按当前视口适配硬盘、显卡、打印机列宽。
    /// </summary>
    private void FitDeviceGrids()
    {
        if (_fittingDeviceGrids)
            return;

        _fittingDeviceGrids = true;
        try
        {
            FitDeviceGrid(dgDisks, ViewModel.DiskRows.Cast<object>().ToList(), _diskMinWidths);
            FitDeviceGrid(dgGpus, ViewModel.GpuRows.Cast<object>().ToList(), _gpuMinWidths);
            FitDeviceGrid(dgPrinters, ViewModel.PrinterRows.Cast<object>().ToList(), _printerMinWidths);
        }
        finally
        {
            _fittingDeviceGrids = false;
        }
    }

    /// <summary>
    /// 适配一张设备表的高度和列宽。
    /// </summary>
    /// <param name="grid">
    /// 设备表。
    /// </param>
    /// <param name="items">
    /// 当前行。
    /// </param>
    /// <param name="declaredMinWidths">
    /// 声明的列最小宽度。
    /// </param>
    private static void FitDeviceGrid(DataGrid? grid, IReadOnlyList<object> items, Dictionary<DataGridColumn, double> declaredMinWidths)
    {
        if (grid is null)
            return;

        foreach (var column in grid.Columns)
            TaktDataGridColumnFit.ApplyColumnChrome(column);

        TaktDataGridColumnFit.ApplyCompactHeight(grid, items.Count);
        TaktDataGridColumnFit.Fit(grid, items, declaredMinWidths);
        TaktVisualTree.Walk(grid, node =>
        {
            if (node is DataGridRow row)
                TaktDataGridColumnFit.ApplyRowOverflow(row);
            return true;
        });
    }

    /// <summary>
    /// 把当前系统信息复制到剪贴板。
    /// </summary>
    /// <param name="sender">
    /// 复制按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var package = new DataPackage();
            package.SetText(ViewModel.BuildCopyText());
            Clipboard.SetContent(package);
            Clipboard.Flush();
            ViewModel.NotifyCopied();
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "复制系统信息失败");
            ViewModel.NotifyCopyFailed();
        }
    }
}
