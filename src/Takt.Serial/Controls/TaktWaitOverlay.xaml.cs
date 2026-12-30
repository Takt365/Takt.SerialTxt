// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktWaitOverlay.xaml.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：界面加载中遮罩：圆形 ProgressRing。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Serilog;
using Takt.Serial.Localization;

namespace Takt.Serial.Controls;

/// <summary>
/// 加载中遮罩的统一调用入口。
/// </summary>
/// <remarks>
/// 登录使用长条遮罩 TaktWaitBarOverlay，界面使用圆形遮罩 TaktWaitOverlay。
/// </remarks>
public interface ITaktWaitSurface
{
    /// <summary>
    /// 显示加载遮罩。
    /// </summary>
    /// <param name="message">
    /// 加载中文案；为空时使用默认文案。
    /// </param>
    void Show(string? message = null);

    /// <summary>
    /// 结束一次加载，并在最短展示时间后隐藏遮罩。
    /// </summary>
    /// <returns>
    /// 隐藏完成任务。
    /// </returns>
    Task HideAsync();

    /// <summary>
    /// 显示遮罩并执行命令，命令结束后隐藏遮罩。
    /// </summary>
    /// <param name="command">
    /// 要执行的命令。
    /// </param>
    /// <param name="parameter">
    /// 命令参数。
    /// </param>
    /// <param name="message">
    /// 加载中文案。
    /// </param>
    /// <returns>
    /// 执行完成任务。
    /// </returns>
    Task RunCommandAsync(ICommand? command, object? parameter, string? message = null);
}

/// <summary>
/// 界面加载中遮罩。
/// </summary>
/// <remarks>
/// 用遮罩层盖住当前区域，并显示圆形 ProgressRing。
/// 查询、刷新过程中显示，结束后隐藏。
/// </remarks>
public sealed partial class TaktWaitOverlay : UserControl, ITaktWaitSurface
{
    private const int MinimumVisibleMilliseconds = 400;

    private static readonly List<WeakReference<ITaktWaitSurface>> Overlays = [];
    private static readonly HashSet<UIElement> InitialLoads = [];

    private int _depth;
    private long _shownAt;
    private int _generation;
    private System.ComponentModel.INotifyPropertyChanged? _busySource;
    private bool _busyOwned;

    /// <summary>
    /// 是否正在加载。
    /// </summary>
    /// <remarks>
    /// true=显示遮罩与加载进度。
    /// </remarks>
    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(TaktWaitOverlay), new PropertyMetadata(false, OnIsActiveChanged));

    /// <summary>
    /// 加载中文案。
    /// </summary>
    /// <remarks>
    /// 显示在圆形进度下方。
    /// </remarks>
    public static readonly DependencyProperty MessageProperty =
        DependencyProperty.Register(nameof(Message), typeof(string), typeof(TaktWaitOverlay), new PropertyMetadata(string.Empty, OnMessageChanged));

    /// <summary>
    /// 构造界面加载遮罩。
    /// </summary>
    public TaktWaitOverlay()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        DataContextChanged += OnDataContextChanged;
        TaktLocalizer.Changed += OnCultureChanged;
    }

    /// <summary>
    /// 是否正在加载。
    /// </summary>
    /// <remarks>
    /// true=显示遮罩与加载进度。
    /// </remarks>
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    /// <summary>
    /// 加载中文案。
    /// </summary>
    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>
    /// 是否跟随数据上下文的 IsBusy。
    /// </summary>
    /// <remarks>
    /// true=数据上下文忙碌时显示遮罩。
    /// </remarks>
    public bool ObserveBusy { get; set; } = true;

    /// <summary>
    /// 显示加载遮罩。
    /// </summary>
    /// <param name="message">
    /// 加载中文案；为空时使用默认文案。
    /// </param>
    public void Show(string? message = null)
    {
        _generation++;
        _depth++;
        _shownAt = Stopwatch.GetTimestamp();
        Message = string.IsNullOrWhiteSpace(message) ? TaktLocalizer.T("ui.text.loading.status") : message;
        IsActive = true;
        ApplyVisual();
    }

    /// <summary>
    /// 结束一次加载，并在最短展示时间后隐藏遮罩。
    /// </summary>
    /// <returns>
    /// 隐藏完成任务。
    /// </returns>
    public async Task HideAsync()
    {
        if (_depth > 0)
            _depth--;
        if (_depth > 0)
            return;

        var generation = _generation;
        var elapsed = Stopwatch.GetElapsedTime(_shownAt).TotalMilliseconds;
        var remain = MinimumVisibleMilliseconds - elapsed;
        if (remain > 0)
            await Task.Delay((int)remain);
        if (generation != _generation || _depth > 0)
            return;
        IsActive = false;
        ApplyVisual();
    }

    /// <summary>
    /// 立即隐藏加载遮罩。
    /// </summary>
    public void HideNow()
    {
        _depth = 0;
        _generation++;
        IsActive = false;
        ApplyVisual();
    }

    /// <summary>
    /// 显示遮罩并执行命令，命令结束后隐藏遮罩。
    /// </summary>
    /// <param name="command">
    /// 要执行的命令。
    /// </param>
    /// <param name="parameter">
    /// 命令参数。
    /// </param>
    /// <param name="message">
    /// 加载中文案。
    /// </param>
    /// <returns>
    /// 执行完成任务。
    /// </returns>
    public async Task RunCommandAsync(ICommand? command, object? parameter, string? message = null)
    {
        if (command is null || !command.CanExecute(parameter))
            return;

        Show(message);
        try
        {
            await WaitForFrameAsync();
            if (command.CanExecute(parameter))
            {
                command.Execute(parameter);
                if (command is IAsyncRelayCommand asyncCommand && asyncCommand.ExecutionTask is Task running)
                    await running;
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "加载过程中的操作失败");
            throw;
        }
        finally
        {
            await HideAsync();
        }
    }

    /// <summary>
    /// 等待界面完成绘制。
    /// </summary>
    /// <returns>
    /// 绘制完成后的任务。
    /// </returns>
    public static Task WaitForFrameAsync()
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var queue = DispatcherQueue.GetForCurrentThread();
        if (queue is null)
        {
            completion.TrySetResult();
            return completion.Task;
        }

        var frames = 0;
        void OnRendering(object? sender, object e)
        {
            frames++;
            if (frames < 2)
                return;
            CompositionTarget.Rendering -= OnRendering;
            completion.TrySetResult();
        }

        CompositionTarget.Rendering += OnRendering;
        _ = Task.Delay(120).ContinueWith(_ =>
        {
            queue.TryEnqueue(() =>
            {
                CompositionTarget.Rendering -= OnRendering;
                completion.TrySetResult();
            });
        }, TaskScheduler.Default);
        return completion.Task;
    }

    /// <summary>
    /// 首次进入页面时先显示加载遮罩，再执行加载。
    /// </summary>
    /// <param name="page">
    /// 即将加载的页面。
    /// </param>
    /// <param name="load">
    /// 加载动作。
    /// </param>
    public static void DeferLoad(UIElement page, Action load)
    {
        if (!InitialLoads.Add(page))
        {
            load();
            return;
        }

        var overlays = FindOverlays(page);
        if (overlays.Count == 0)
        {
            load();
            return;
        }

        foreach (var overlay in overlays)
            overlay.Show(TaktLocalizer.T("ui.text.querying.status"));

        _ = RunDeferredAsync(overlays, load);
    }

    /// <summary>
    /// 首次进入页面时先显示加载遮罩，再执行异步加载。
    /// </summary>
    /// <param name="page">
    /// 即将加载的页面。
    /// </param>
    /// <param name="load">
    /// 异步加载动作。
    /// </param>
    public static void DeferLoad(UIElement page, Func<Task> load)
    {
        if (!InitialLoads.Add(page))
        {
            _ = load();
            return;
        }

        var overlays = FindOverlays(page);
        if (overlays.Count == 0)
        {
            _ = load();
            return;
        }

        foreach (var overlay in overlays)
            overlay.Show(TaktLocalizer.T("ui.text.querying.status"));

        _ = RunDeferredAsync(overlays, load);
    }

    /// <summary>
    /// 包装按钮命令，使点击后先显示所属加载遮罩。
    /// </summary>
    /// <param name="button">
    /// 目标按钮。
    /// </param>
    /// <param name="source">
    /// 读取原命令。
    /// </param>
    /// <param name="messageKey">
    /// 加载中文案键。
    /// </param>
    /// <param name="alwaysCanExecute">
    /// true=按钮始终可点。刷新按钮使用。
    /// </param>
    public static void Attach(Button button, Func<ICommand?> source, string messageKey, bool alwaysCanExecute = false)
    {
        if (button.Command is TaktWaitCommand)
            return;

        ICommand? captured = button.Command;
        button.Command = new TaktWaitCommand(
            button,
            () => ResolveInnerCommand(source, ref captured),
            messageKey,
            alwaysCanExecute);
    }

    /// <summary>
    /// 解析等待包装要执行的原命令。
    /// </summary>
    /// <param name="source">
    /// 读取原命令。
    /// </param>
    /// <param name="captured">
    /// 包装前或最近一次读到的原命令。
    /// </param>
    /// <returns>
    /// 原命令；读到包装命令自身时返回已捕获的原命令。
    /// </returns>
    /// <remarks>
    /// 调用方若写成读取按钮自身 Command，包装后会再次读到等待命令。
    /// 这里丢弃等待命令，避免 CanExecute 与 Execute 互相调用撑爆调用栈。
    /// </remarks>
    private static ICommand? ResolveInnerCommand(Func<ICommand?> source, ref ICommand? captured)
    {
        var current = source();
        if (current is TaktWaitCommand)
            return captured;
        if (current is not null)
            captured = current;
        return current ?? captured;
    }

    /// <summary>
    /// 原命令到位后重新计算包装命令的可执行状态。
    /// </summary>
    /// <param name="button">
    /// 已包装等待命令的按钮。
    /// </param>
    public static void NotifyCanExecuteChanged(Button button)
    {
        if (button.Command is TaktWaitCommand command)
            command.RaiseCanExecuteChanged();
    }

    /// <summary>
    /// 登记一个加载遮罩。
    /// </summary>
    /// <param name="surface">
    /// 加载遮罩。
    /// </param>
    internal static void Register(ITaktWaitSurface surface)
    {
        Overlays.RemoveAll(reference => !reference.TryGetTarget(out _));
        if (!Overlays.Any(reference => reference.TryGetTarget(out var overlay) && ReferenceEquals(overlay, surface)))
            Overlays.Add(new WeakReference<ITaktWaitSurface>(surface));
    }

    /// <summary>
    /// 查找元素所属的加载遮罩。
    /// </summary>
    /// <param name="start">
    /// 起点元素。
    /// </param>
    /// <returns>
    /// 所属遮罩；找不到时返回 null。
    /// </returns>
    public static ITaktWaitSurface? FindOwner(DependencyObject? start)
    {
        DependencyObject? node = start;
        var visited = new HashSet<DependencyObject>();
        while (node is not null && visited.Add(node))
        {
            if (node is ITaktWaitSurface surface)
                return surface;
            if (node is TaktDataTable or TaktTreeTable or UserControl)
            {
                var nested = FindDescendant(node);
                if (nested is not null)
                    return nested;
            }
            node = VisualTreeHelper.GetParent(node);
        }

        return null;
    }

    /// <summary>
    /// 收集页面内可见的加载遮罩。
    /// </summary>
    /// <param name="root">
    /// 页面根元素。
    /// </param>
    /// <returns>
    /// 页面内可见的加载遮罩。
    /// </returns>
    private static List<ITaktWaitSurface> FindOverlays(DependencyObject root)
    {
        var found = new List<ITaktWaitSurface>();
        Collect(root, found, []);
        if (found.Count == 0)
        {
            foreach (var reference in Overlays.ToArray())
            {
                if (reference.TryGetTarget(out var overlay) && overlay is DependencyObject node && IsDescendantOf(node, root) && IsShown(node))
                    found.Add(overlay);
            }
        }
        return found;
    }

    /// <summary>
    /// 收集可见的加载遮罩。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <param name="found">
    /// 结果集合。
    /// </param>
    /// <param name="visited">
    /// 已访问节点，防止 Content 与可视树互相引用时循环遍历。
    /// </param>
    private static void Collect(DependencyObject node, List<ITaktWaitSurface> found, HashSet<DependencyObject> visited)
    {
        var stack = new Stack<DependencyObject>();
        stack.Push(node);
        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if (!visited.Add(current))
                continue;
            if (current is UIElement element && element.Visibility != Visibility.Visible && current is not ITaktWaitSurface)
                continue;
            if (current is ITaktWaitSurface overlay)
            {
                found.Add(overlay);
                continue;
            }

            var count = VisualTreeHelper.GetChildrenCount(current);
            if (count == 0)
            {
                if (current is UserControl userControl && userControl.Content is DependencyObject content)
                    stack.Push(content);
                else if (current is Panel panel)
                {
                    for (var i = panel.Children.Count - 1; i >= 0; i--)
                        stack.Push(panel.Children[i]);
                }
                else if (current is Border border && border.Child is DependencyObject child)
                    stack.Push(child);
                else if (current is ContentControl contentControl && contentControl.Content is DependencyObject inner)
                    stack.Push(inner);
                continue;
            }

            for (var i = count - 1; i >= 0; i--)
                stack.Push(VisualTreeHelper.GetChild(current, i));
        }
    }

    /// <summary>
    /// 判断元素及其祖先是否可见。
    /// </summary>
    /// <param name="node">
    /// 待判断元素。
    /// </param>
    /// <returns>
    /// 可见时为 true。
    /// </returns>
    private static bool IsShown(DependencyObject node)
    {
        DependencyObject? current = node;
        var visited = new HashSet<DependencyObject>();
        while (current is not null && visited.Add(current))
        {
            if (current is UIElement element && current is not ITaktWaitSurface && element.Visibility != Visibility.Visible)
                return false;
            current = VisualTreeHelper.GetParent(current);
        }
        return true;
    }

    /// <summary>
    /// 查找子孙中的加载遮罩。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <returns>
    /// 找到的遮罩；找不到时返回 null。
    /// </returns>
    private static ITaktWaitSurface? FindDescendant(DependencyObject node)
        => TaktVisualTree.Find<ITaktWaitSurface>(node, current => current as ITaktWaitSurface);

    /// <summary>
    /// 判断节点是否位于指定祖先之下。
    /// </summary>
    /// <param name="node">
    /// 待判断节点。
    /// </param>
    /// <param name="ancestor">
    /// 祖先节点。
    /// </param>
    /// <returns>
    /// 位于祖先之下时为 true。
    /// </returns>
    private static bool IsDescendantOf(DependencyObject node, DependencyObject ancestor)
    {
        DependencyObject? current = node;
        var visited = new HashSet<DependencyObject>();
        while (current is not null && visited.Add(current))
        {
            if (ReferenceEquals(current, ancestor))
                return true;
            current = VisualTreeHelper.GetParent(current);
        }
        return false;
    }

    /// <summary>
    /// 遮罩绘制后再执行同步加载。
    /// </summary>
    /// <param name="overlays">
    /// 已显示的遮罩。
    /// </param>
    /// <param name="load">
    /// 加载动作。
    /// </param>
    /// <returns>
    /// 加载完成任务。
    /// </returns>
    private static async Task RunDeferredAsync(List<ITaktWaitSurface> overlays, Action load)
    {
        try
        {
            await WaitForFrameAsync();
            load();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "首次加载失败");
        }
        finally
        {
            foreach (var overlay in overlays)
                await overlay.HideAsync();
        }
    }

    /// <summary>
    /// 遮罩绘制后再执行异步加载。
    /// </summary>
    /// <param name="overlays">
    /// 已显示的遮罩。
    /// </param>
    /// <param name="load">
    /// 异步加载动作。
    /// </param>
    /// <returns>
    /// 加载完成任务。
    /// </returns>
    private static async Task RunDeferredAsync(List<ITaktWaitSurface> overlays, Func<Task> load)
    {
        try
        {
            await WaitForFrameAsync();
            await load();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "首次加载失败");
        }
        finally
        {
            foreach (var overlay in overlays)
                await overlay.HideAsync();
        }
    }

    /// <summary>
    /// 载入后登记遮罩。
    /// </summary>
    /// <param name="sender">
    /// 遮罩。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Register(this);
        TaktLocalizer.Changed -= OnCultureChanged;
        TaktLocalizer.Changed += OnCultureChanged;
        WatchBusySource();
        ApplyVisual();
    }

    /// <summary>
    /// 卸载时取消语言切换订阅。
    /// </summary>
    /// <param name="sender">
    /// 遮罩。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        TaktLocalizer.Changed -= OnCultureChanged;
        if (_busySource is not null)
            _busySource.PropertyChanged -= OnBusySourceChanged;
        _busySource = null;
    }

    /// <summary>
    /// 数据上下文变化后重新监视忙碌状态。
    /// </summary>
    /// <param name="sender">
    /// 遮罩。
    /// </param>
    /// <param name="e">
    /// 数据上下文变更。
    /// </param>
    private void OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs e)
        => WatchBusySource();

    /// <summary>
    /// 监视数据上下文上的 IsBusy。
    /// </summary>
    /// <remarks>
    /// 没有查询栏的扫描表格不监视，避免每次扫码都出现加载遮罩。
    /// </remarks>
    private void WatchBusySource()
    {
        if (_busySource is not null)
            _busySource.PropertyChanged -= OnBusySourceChanged;
        _busySource = null;
        if (!ObserveBusy || IsScanTable())
            return;
        _busySource = DataContext as System.ComponentModel.INotifyPropertyChanged;
        if (_busySource is not null)
            _busySource.PropertyChanged += OnBusySourceChanged;
    }

    /// <summary>
    /// 判断当前遮罩是否属于没有查询栏的表格。
    /// </summary>
    /// <returns>
    /// 属于没有查询栏的表格时为 true。
    /// </returns>
    private bool IsScanTable()
    {
        DependencyObject? node = VisualTreeHelper.GetParent(this);
        while (node is not null)
        {
            if (node is TaktDataTable table)
                return !table.ShowQueryBar;
            if (node is TaktTreeTable)
                return false;
            node = VisualTreeHelper.GetParent(node);
        }
        return false;
    }

    /// <summary>
    /// 数据上下文忙碌状态变化时同步加载遮罩。
    /// </summary>
    /// <param name="sender">
    /// 数据上下文。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private void OnBusySourceChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != "IsBusy" || sender is null)
            return;
        var property = sender.GetType().GetProperty("IsBusy");
        if (property?.GetValue(sender) is not bool busy)
            return;

        if (busy)
        {
            if (_depth == 0)
            {
                _busyOwned = true;
                Show(TaktLocalizer.T("ui.text.querying.status"));
            }
            return;
        }

        if (_busyOwned)
        {
            _busyOwned = false;
            _ = HideAsync();
        }
    }

    /// <summary>
    /// 语言切换后刷新加载文案。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnCultureChanged(object? sender, EventArgs e)
    {
        if (DispatcherQueue is null || DispatcherQueue.HasThreadAccess)
        {
            ApplyVisual();
            return;
        }

        DispatcherQueue.TryEnqueue(ApplyVisual);
    }

    /// <summary>
    /// 加载状态变化后更新遮罩。
    /// </summary>
    /// <param name="d">
    /// 遮罩。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktWaitOverlay overlay)
            overlay.ApplyVisual();
    }

    /// <summary>
    /// 加载文案变化后更新遮罩。
    /// </summary>
    /// <param name="d">
    /// 遮罩。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnMessageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktWaitOverlay overlay)
            overlay.ApplyVisual();
    }

    /// <summary>
    /// 按当前状态显示或隐藏遮罩。
    /// </summary>
    private void ApplyVisual()
    {
        Visibility = IsActive ? Visibility.Visible : Visibility.Collapsed;
        if (prWait is not null)
            prWait.IsActive = IsActive;
        if (tbWait is not null)
            tbWait.Text = string.IsNullOrWhiteSpace(Message) ? TaktLocalizer.T("ui.text.loading.status") : Message;
    }

    /// <summary>
    /// 把按钮命令换成等待包装命令。
    /// </summary>
    /// <remarks>
    /// 包装后点击会先显示加载遮罩，再执行原命令。
    /// </remarks>
    private sealed class TaktWaitCommand : ICommand
    {
        private readonly Button _button;
        private readonly Func<ICommand?> _source;
        private readonly string _messageKey;
        private readonly bool _alwaysCanExecute;
        private ICommand? _inner;
        private bool _running;

        /// <summary>
        /// 构造等待包装命令。
        /// </summary>
        /// <param name="button">
        /// 目标按钮。
        /// </param>
        /// <param name="source">
        /// 读取原命令。
        /// </param>
        /// <param name="messageKey">
        /// 加载中文案键。
        /// </param>
        /// <param name="alwaysCanExecute">
        /// true=始终可执行。刷新按钮使用。
        /// </param>
        public TaktWaitCommand(Button button, Func<ICommand?> source, string messageKey, bool alwaysCanExecute)
        {
            _button = button;
            _source = source;
            _messageKey = messageKey;
            _alwaysCanExecute = alwaysCanExecute;
            _button.Loaded += OnButtonLoaded;
        }

        /// <summary>
        /// 可执行状态变化。
        /// </summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// 判断原命令是否可执行。
        /// </summary>
        /// <param name="parameter">
        /// 命令参数。
        /// </param>
        /// <returns>
        /// 可执行时为 true。
        /// </returns>
        public bool CanExecute(object? parameter)
        {
            if (_alwaysCanExecute)
                return true;

            var inner = RefreshInner();
            return !_running && (inner is null || inner.CanExecute(parameter));
        }

        /// <summary>
        /// 通知按钮重新读取可执行状态。
        /// </summary>
        public void RaiseCanExecuteChanged()
            => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// 显示加载遮罩后执行原命令。
        /// </summary>
        /// <param name="parameter">
        /// 命令参数。
        /// </param>
        public async void Execute(object? parameter)
        {
            var inner = RefreshInner();
            if (_running || inner is null)
                return;

            _running = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            var overlay = FindOwner(_button);
            try
            {
                if (overlay is not null)
                    await overlay.RunCommandAsync(inner, parameter, TaktLocalizer.T(_messageKey));
                else
                    inner.Execute(parameter);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "等待命令执行失败");
            }
            finally
            {
                _running = false;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// 按钮载入后订阅原命令的可执行状态。
        /// </summary>
        /// <param name="sender">
        /// 按钮。
        /// </param>
        /// <param name="e">
        /// 路由事件。
        /// </param>
        private void OnButtonLoaded(object sender, RoutedEventArgs e)
        {
            RefreshInner();
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// 同步原命令。
        /// </summary>
        /// <returns>
        /// 当前原命令。
        /// </returns>
        private ICommand? RefreshInner()
        {
            var current = _source();
            if (current is TaktWaitCommand)
                current = _inner is TaktWaitCommand ? null : _inner;
            if (ReferenceEquals(current, this))
                current = null;
            if (ReferenceEquals(current, _inner))
                return _inner;
            if (_inner is not null)
                _inner.CanExecuteChanged -= OnInnerCanExecuteChanged;
            _inner = current;
            if (_inner is not null)
                _inner.CanExecuteChanged += OnInnerCanExecuteChanged;
            return _inner;
        }

        /// <summary>
        /// 原命令可执行状态变化时转发。
        /// </summary>
        /// <param name="sender">
        /// 原命令。
        /// </param>
        /// <param name="e">
        /// 事件参数。
        /// </param>
        private void OnInnerCanExecuteChanged(object? sender, EventArgs e)
            => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
