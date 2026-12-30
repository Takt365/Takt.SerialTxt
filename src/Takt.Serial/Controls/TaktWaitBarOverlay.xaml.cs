// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktWaitBarOverlay.xaml.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：登录加载中遮罩：长条不确定进度条。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;
using Takt.Serial.Localization;

namespace Takt.Serial.Controls;

/// <summary>
/// 登录加载中遮罩。
/// </summary>
/// <remarks>
/// 用遮罩层盖住登录窗，并显示长条不确定 ProgressBar。
/// </remarks>
public sealed partial class TaktWaitBarOverlay : UserControl, ITaktWaitSurface
{
    private const int MinimumVisibleMilliseconds = 400;

    private int _depth;
    private long _shownAt;
    private int _generation;

    /// <summary>
    /// 是否正在加载。
    /// </summary>
    /// <remarks>
    /// true=显示遮罩与长条进度。
    /// </remarks>
    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(TaktWaitBarOverlay), new PropertyMetadata(false, OnStateChanged));

    /// <summary>
    /// 加载中文案。
    /// </summary>
    /// <remarks>
    /// 显示在长条进度下方。
    /// </remarks>
    public static readonly DependencyProperty MessageProperty =
        DependencyProperty.Register(nameof(Message), typeof(string), typeof(TaktWaitBarOverlay), new PropertyMetadata(string.Empty, OnStateChanged));

    /// <summary>
    /// 构造登录加载遮罩。
    /// </summary>
    public TaktWaitBarOverlay()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        TaktLocalizer.Changed += OnCultureChanged;
    }

    /// <summary>
    /// 是否正在加载。
    /// </summary>
    /// <remarks>
    /// true=显示遮罩与长条进度。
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
    /// 登录窗由登录流程自己驱动遮罩，因此默认不跟随。
    /// </remarks>
    public bool ObserveBusy { get; set; }

    /// <summary>
    /// 显示加载遮罩。
    /// </summary>
    /// <param name="message">
    /// 加载中文案；为空时使用登录中文案。
    /// </param>
    public void Show(string? message = null)
    {
        _generation++;
        _depth++;
        _shownAt = Stopwatch.GetTimestamp();
        Message = string.IsNullOrWhiteSpace(message) ? TaktLocalizer.T("ui.text.signing.status") : message;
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
            await TaktWaitOverlay.WaitForFrameAsync();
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
        TaktWaitOverlay.Register(this);
        TaktLocalizer.Changed -= OnCultureChanged;
        TaktLocalizer.Changed += OnCultureChanged;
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
        => TaktLocalizer.Changed -= OnCultureChanged;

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
    private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktWaitBarOverlay overlay)
            overlay.ApplyVisual();
    }

    /// <summary>
    /// 按当前状态显示或隐藏遮罩。
    /// </summary>
    private void ApplyVisual()
    {
        Visibility = IsActive ? Visibility.Visible : Visibility.Collapsed;
        if (pbWaitBar is not null)
            pbWaitBar.IsIndeterminate = IsActive;
        if (tbWaitBar is not null)
            tbWaitBar.Text = TaktLocalizer.T(string.IsNullOrWhiteSpace(Message) ? "ui.text.signing.status" : Message);
    }
}
