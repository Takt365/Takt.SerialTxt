// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktMainViewModel.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口状态栏与子页引用。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.Mvvm.ComponentModel;
using Takt.Serial.Services;
using Takt.Serial.Composition;
using Takt.Serial.Localization;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 主窗口 ViewModel。
/// </summary>
public partial class TaktMainViewModel : ObservableObject
{
    /// <summary>
    /// 成品序号页视图模型。
    /// </summary>
    public TaktSerialViewModel Download { get; }
    /// <summary>
    /// 序号报表页视图模型。
    /// </summary>
    public TaktSerialReportViewModel Report { get; }
    /// <summary>
    /// 系统日志页。
    /// </summary>
    public TaktSystemLogViewModel Log { get; }
    /// <summary>
    /// 权限页视图模型。
    /// </summary>
    public TaktPermViewModel Perm { get; }
    /// <summary>
    /// 语言管理。
    /// </summary>
    public TaktCultureManageViewModel Culture { get; }
    /// <summary>
    /// 翻译管理。
    /// </summary>
    public TaktTranslationManageViewModel Translation { get; }
    /// <summary>
    /// 执行状态短文案。
    /// </summary>

    [ObservableProperty]
    public partial string ExecutionStatusText { get; set; } = "ui.text.ready.message";
    /// <summary>
    /// 执行状态完整说明。
    /// </summary>

    [ObservableProperty]
    public partial string ExecutionStatusDetailText { get; set; } = "ui.text.ready.message";
    /// <summary>
    /// 版权文案。
    /// </summary>

    public string CopyrightText => TaktAppCopyright.Text;
    /// <summary>
    /// 版本号。
    /// </summary>

    public string VersionText => TaktAppCopyright.VersionText;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="download">
    /// 成品序号页视图模型。
    /// </param>
    /// <param name="report">
    /// 序号报表页视图模型。
    /// </param>
    /// <param name="log">
    /// 系统日志页。
    /// </param>
    /// <param name="perm">
    /// 权限页视图模型。
    /// </param>
    /// <param name="culture">
    /// 语言管理。
    /// </param>
    /// <param name="translation">
    /// 翻译管理。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    public TaktMainViewModel(
        TaktSerialViewModel download,
        TaktSerialReportViewModel report,
        TaktSystemLogViewModel log,
        TaktPermViewModel perm,
        TaktCultureManageViewModel culture,
        TaktTranslationManageViewModel translation,
        ITaktAppStatusService appStatus)
    {
        Download = download;
        Report = report;
        Log = log;
        Perm = perm;
        Culture = culture;
        Translation = translation;
        _appStatus = appStatus;
        appStatus.Changed += (_, _) => ApplyStatus(appStatus);
        TaktLocalizer.Changed += (_, _) => ApplyStatus(_appStatus);
        appStatus.Set("ui.text.ready.message");
        ApplyStatus(appStatus);
    }

    /// <summary>
    /// 状态栏服务。
    /// </summary>
    private readonly ITaktAppStatusService _appStatus;

    /// <summary>
    /// 按当前语言刷新状态栏短文案与完整说明。
    /// </summary>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    private void ApplyStatus(ITaktAppStatusService appStatus)
    {
        ExecutionStatusText = TaktAppStatusService.TruncateForStatusBar(TaktLocalizer.T(appStatus.Message));
        ExecutionStatusDetailText = TaktLocalizer.T(appStatus.DetailMessage);
        OnPropertyChanged(nameof(CopyrightText));
        OnPropertyChanged(nameof(VersionText));
    }
}

