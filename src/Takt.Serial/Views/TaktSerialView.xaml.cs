// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktSerialView.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：成品序号页代码隐藏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Services;
using Takt.Services.Implementations.Auth;
using Takt.Services.Implementations.Biz;
using Takt.Serial.Scheduling;
using Takt.Models.Common;
using Takt.Serial.ViewModels;
using Takt.Serial.Controls;
using Takt.Serial.Localization;
using Takt.Serial.Services;

namespace Takt.Serial.Views;

/// <summary>
/// 成品序号页。
/// </summary>
public sealed partial class TaktSerialView : UserControl
{
    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktSerialViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktSerialView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定视图模型。
    /// </summary>
    /// <param name="viewModel">
    /// 成品序号页视图模型。
    /// </param>
    public void Attach(TaktSerialViewModel viewModel)
    {
        if (ViewModel is not null)
            ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
        ViewModel = viewModel;
        DataContext = viewModel;
        ViewModel.ExecutionLogs.PageItems.CollectionChanged -= OnExecutionLogsChanged;
        ViewModel.ExecutionLogs.PageItems.CollectionChanged += OnExecutionLogsChanged;
        ViewModel.PropertyChanged += OnViewModelPropertyChanged;
        SyncScheduleButton();
    }

    /// <summary>
    /// 定时开关变化后同步按钮图标与样式。
    /// </summary>
    /// <param name="sender">
    /// 视图模型。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    /// <remarks>
    /// 定时用 Clock 与绿色样式，停止用 Stop 与红色样式。
    /// </remarks>
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(TaktSerialViewModel.IsScheduleOn) or nameof(TaktSerialViewModel.ScheduleButtonText))
            SyncScheduleButton();
    }

    /// <summary>
    /// 按定时开关刷新定时按钮图标与颜色。
    /// </summary>
    /// <remarks>
    /// 未开启使用 ScheduleButtonStyle，已开启使用 ScheduleStopButtonStyle。
    /// </remarks>
    private void SyncScheduleButton()
    {
        var scheduleOn = ViewModel.IsScheduleOn;
        icoSchedule.Symbol = scheduleOn ? Symbol.Stop : Symbol.Clock;
        var styleKey = scheduleOn ? "ScheduleStopButtonStyle" : "ScheduleButtonStyle";
        btnSchedule.Style = (Style)Application.Current.Resources[styleKey];
    }

    /// <summary>
    /// 执行日志新增后滚动到最后一行。
    /// </summary>
    /// <param name="sender">
    /// 当前页日志集合。
    /// </param>
    /// <param name="e">
    /// 集合变更。
    /// </param>
    private void OnExecutionLogsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (ViewModel.ExecutionLogs.PageItems.Count == 0)
            return;
        if (!CanScrollExecutionLog())
            return;

        var item = ViewModel.ExecutionLogs.PageItems[^1];
        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () => ScrollExecutionLogIntoView(item));
    }

    /// <summary>
    /// 把指定执行日志行滚进可见区域。
    /// </summary>
    /// <param name="item">
    /// 当前页最后一行日志。
    /// </param>
    /// <remarks>
    /// 集合刚 Reset 或刚追加时立刻 ScrollIntoView，DataGrid 行模板会抛出 Invalid row index。
    /// 延后到布局完成后再滚动，滚动失败只记调试日志，不影响定时启停。
    /// </remarks>
    private void ScrollExecutionLogIntoView(string item)
    {
        try
        {
            if (!CanScrollExecutionLog())
                return;
            if (ViewModel.ExecutionLogs.PageItems.Count == 0)
                return;
            if (!ViewModel.ExecutionLogs.PageItems.Contains(item))
                return;
            ucExecutionLogTable.Grid.ScrollIntoView(item, null);
        }
        catch (Exception ex)
        {
            Serilog.Log.Debug(ex, "执行日志滚动到末行失败");
        }
    }

    /// <summary>
    /// 执行日志表当前是否可以滚动。
    /// </summary>
    /// <returns>
    /// 页面可见且表格已完成布局时为 true。
    /// </returns>
    /// <remarks>
    /// 系统设置页测试 FTP 时，定时任务页处于折叠状态。
    /// 此时对零尺寸表格 ScrollIntoView 会触发 Measure 失败。
    /// </remarks>
    private bool CanScrollExecutionLog()
    {
        if (Visibility != Visibility.Visible || !IsLoaded)
            return false;
        var grid = ucExecutionLogTable.Grid;
        return grid is not null
            && grid.Visibility == Visibility.Visible
            && grid.IsLoaded
            && grid.ActualWidth > 0
            && grid.ActualHeight > 0;
    }

    /// <summary>
    /// 切换定时任务开关。
    /// </summary>
    /// <param name="sender">
    /// 定时按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnScheduleClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanToggleSchedule)
            return;

        if (ViewModel.IsScheduleOn)
        {
            ViewModel.StopSchedule();
            return;
        }

        ViewModel.StartSchedule();
    }

    /// <summary>
    /// 弹出手工执行时间范围并执行一次。
    /// </summary>
    /// <param name="sender">
    /// 执行按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    /// <remarks>
    /// 主按钮 ExecuteButtonStyle，关闭按钮 CloseButtonStyle。
    /// </remarks>
    private async void OnManualClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanRunManual)
            return;

        var (defaultStart, defaultEnd) = TaktSerialRunService.CurrentWindow(DateTime.Now);
        var startDate = CreateDatePicker(defaultStart);
        var startTime = CreateTimePicker(defaultStart);
        var endDate = CreateDatePicker(defaultEnd);
        var endTime = CreateTimePicker(defaultEnd);

        var panel = new StackPanel { Spacing = 12, Width = 420 };
        panel.Children.Add(CreateRangeRow("ui.text.start.message", startDate, startTime));
        panel.Children.Add(CreateRangeRow("ui.text.end.message", endDate, endTime));
        panel.Children.Add(new TextBlock
        {
            Text = "ui.text.readtheinternaldatabaseaccordingtothesta.message",
            TextWrapping = TextWrapping.WrapWholeWords,
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        });

        var commands = TaktDialogCommandBar.Create("ui.text.execute.label", "ui.text.execute.hint", "ui.text.cancel.label", TaktLocalizer.DiscardAndCloseHint("ui.text.execute.label"));
        var dialog = new ContentDialog
        {
            Title = "ui.text.manualexecution.message",
            Content = TaktDialogCommandBar.Wrap(panel, commands),
            XamlRoot = XamlRoot
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        commands.Bind(dialog);
        await TaktContentDialogHelper.ShowAsync(dialog);
        if (commands.Result != ContentDialogResult.Primary)
            return;
        if (startDate.Date is null || endDate.Date is null)
        {
            ViewModel.ShowScheduleMessage("ui.text.pleaseselectastartandenddate.required");
            return;
        }

        var rangeStart = startDate.Date.Value.LocalDateTime.Date + startTime.Time;
        var rangeEnd = endDate.Date.Value.LocalDateTime.Date + endTime.Time;
        if (rangeStart > rangeEnd)
        {
            ViewModel.ShowScheduleMessage("ui.text.thestarttimecannotbelaterthantheendtime.message");
            return;
        }

        await ViewModel.RunManualAsync(rangeStart, rangeEnd);
    }

    /// <summary>
    /// 弹出手工压缩年月并压缩一次。
    /// </summary>
    /// <param name="sender">
    /// 压缩按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    /// <remarks>
    /// 主按钮 CompressButtonStyle，关闭按钮 CloseButtonStyle。
    /// </remarks>
    private async void OnCompressClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanCompress)
            return;

        var defaultMonth = DateTime.Now.AddMonths(-1);
        var yearBox = new ComboBox
        {
            Header = "ui.text.year.message",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 120
        };
        for (var y = DateTime.Now.Year; y >= DateTime.Now.Year - 10; y--)
            yearBox.Items.Add(y);
        yearBox.SelectedItem = defaultMonth.Year;

        var monthBox = new ComboBox
        {
            Header = "ui.text.month.message",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 100
        };
        for (var m = 1; m <= 12; m++)
            monthBox.Items.Add(m);
        monthBox.SelectedItem = defaultMonth.Month;

        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(monthBox, 1);
        row.Children.Add(yearBox);
        row.Children.Add(monthBox);

        var panel = new StackPanel { Spacing = 12, Width = 320 };
        panel.Children.Add(row);
        panel.Children.Add(new TextBlock
        {
            Text = "ui.text.onlycompresstheselectedmonthandgeneratey.message",
            TextWrapping = TextWrapping.WrapWholeWords,
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        });

        var commands = TaktDialogCommandBar.Create("ui.text.compression2.label", "ui.text.compression2.hint", "ui.text.cancel.label", TaktLocalizer.DiscardAndCloseHint("ui.text.compression2.label"));
        var dialog = new ContentDialog
        {
            Title = "ui.text.manualcompression.message",
            Content = TaktDialogCommandBar.Wrap(panel, commands),
            XamlRoot = XamlRoot
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        commands.Bind(dialog);
        await TaktContentDialogHelper.ShowAsync(dialog);
        if (commands.Result != ContentDialogResult.Primary)
            return;
        if (yearBox.SelectedItem is not int year || monthBox.SelectedItem is not int month)
        {
            ViewModel.ShowScheduleMessage("ui.text.pleaseselectayearandmonth.required");
            return;
        }

        await ViewModel.RunCompressManualAsync(year, month);
    }

    /// <summary>
    /// 创建日期选择器。
    /// </summary>
    /// <param name="value">
    /// 默认日期。
    /// </param>
    /// <returns>
    /// 日期选择器。
    /// </returns>
    private static CalendarDatePicker CreateDatePicker(DateTime value)
        => new()
        {
            Date = new DateTimeOffset(DateTime.SpecifyKind(value.Date, DateTimeKind.Local)),
            DateFormat = TaktCultureFormat.WinUiDateFormat,
            PlaceholderText = "ui.text.selectdate.message",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 180
        };

    /// <summary>
    /// 创建时间选择器。
    /// </summary>
    /// <param name="value">
    /// 默认时间。
    /// </param>
    /// <returns>
    /// 时间选择器。
    /// </returns>
    private static TimePicker CreateTimePicker(DateTime value)
        => new()
        {
            Time = value.TimeOfDay,
            ClockIdentifier = TaktCultureFormat.IsTwelveHourClock ? "12HourClock" : "24HourClock",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 140
        };

    /// <summary>
    /// 创建开始或结束时间行。
    /// </summary>
    /// <param name="label">
    /// 行标签。
    /// </param>
    /// <param name="datePicker">
    /// 日期选择器。
    /// </param>
    /// <param name="timePicker">
    /// 时间选择器。
    /// </param>
    /// <returns>
    /// 时间范围行。
    /// </returns>
    private static Grid CreateRangeRow(string label, CalendarDatePicker datePicker, TimePicker timePicker)
    {
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(56) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(160) });
        var text = new TextBlock
        {
            Text = label,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetColumn(datePicker, 1);
        Grid.SetColumn(timePicker, 2);
        row.Children.Add(text);
        row.Children.Add(datePicker);
        row.Children.Add(timePicker);
        return row;
    }
}
