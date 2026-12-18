using System.Collections.Specialized;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Services;
using Takt.Wpf.Helpers;
using Takt.Wpf.Scheduling;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

public sealed partial class TaktSerialView : UserControl
{
    public TaktSerialViewModel ViewModel { get; private set; } = null!;

    public TaktSerialView()
    {
        InitializeComponent();
    }

    public void Attach(TaktSerialViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        ViewModel.ExecutionLogs.CollectionChanged -= OnExecutionLogsChanged;
        ViewModel.ExecutionLogs.CollectionChanged += OnExecutionLogsChanged;
    }

    private void OnExecutionLogsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (ExecutionLogList.Items.Count == 0)
            return;
        ExecutionLogList.ScrollIntoView(ExecutionLogList.Items[^1]);
    }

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

    private async void OnManualClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanManualOrTest)
            return;

        var (defaultStart, defaultEnd) = TaktSerialRunService.CurrentWindow(DateTime.Now);
        var startDate = CreateDatePicker(defaultStart);
        var startTime = CreateTimePicker(defaultStart);
        var endDate = CreateDatePicker(defaultEnd);
        var endTime = CreateTimePicker(defaultEnd);

        var panel = new StackPanel { Spacing = 12, Width = 420 };
        panel.Children.Add(CreateRangeRow("开始", startDate, startTime));
        panel.Children.Add(CreateRangeRow("结束", endDate, endTime));
        panel.Children.Add(new TextBlock
        {
            Text = "按开始、结束时间读取内部库。默认是当前上午或下午窗口。",
            TextWrapping = TextWrapping.WrapWholeWords,
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        });

        var dialog = new ContentDialog
        {
            Title = "手工执行",
            Content = panel,
            PrimaryButtonText = "执行",
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = XamlRoot
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        var result = await dialog.ShowAsync();
        if (result != ContentDialogResult.Primary)
            return;
        if (startDate.Date is null || endDate.Date is null)
        {
            ViewModel.ShowScheduleMessage("请选择开始日期和结束日期。");
            return;
        }

        var rangeStart = startDate.Date.Value.LocalDateTime.Date + startTime.Time;
        var rangeEnd = endDate.Date.Value.LocalDateTime.Date + endTime.Time;
        if (rangeStart > rangeEnd)
        {
            ViewModel.ShowScheduleMessage("开始时间不能晚于结束时间。");
            return;
        }

        await ViewModel.RunManualAsync(rangeStart, rangeEnd);
    }

    private async void OnCompressClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanManualOrTest)
            return;

        var defaultMonth = DateTime.Now.AddMonths(-1);
        var yearBox = new ComboBox
        {
            Header = "年",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 120
        };
        for (var y = DateTime.Now.Year; y >= DateTime.Now.Year - 10; y--)
            yearBox.Items.Add(y);
        yearBox.SelectedItem = defaultMonth.Year;

        var monthBox = new ComboBox
        {
            Header = "月",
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
            Text = "只压缩所选月份，生成 yyyyMM_manual.zip；已存在则加序号，不覆盖。",
            TextWrapping = TextWrapping.WrapWholeWords,
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        });

        var dialog = new ContentDialog
        {
            Title = "手工压缩",
            Content = panel,
            PrimaryButtonText = "压缩",
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = XamlRoot
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        var result = await dialog.ShowAsync();
        if (result != ContentDialogResult.Primary)
            return;
        if (yearBox.SelectedItem is not int year || monthBox.SelectedItem is not int month)
        {
            ViewModel.ShowScheduleMessage("请选择年月。");
            return;
        }

        await ViewModel.RunCompressManualAsync(year, month);
    }

    private static CalendarDatePicker CreateDatePicker(DateTime value)
        => new()
        {
            Date = new DateTimeOffset(DateTime.SpecifyKind(value.Date, DateTimeKind.Local)),
            DateFormat = "{year.full}/{month.integer(2)}/{day.integer(2)}",
            PlaceholderText = "选择日期",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 180
        };

    private static TimePicker CreateTimePicker(DateTime value)
        => new()
        {
            Time = value.TimeOfDay,
            ClockIdentifier = "24HourClock",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 140
        };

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
