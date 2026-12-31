// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：ITaktDialogService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：对话框服务契约。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;

namespace Takt.Serial.Services;

/// <summary>
/// 对话框服务：附着窗口 + 提示/错误/确认/字段录入/穿梭框/导入弹窗/导出弹窗。
/// </summary>
public interface ITaktDialogService
{
    /// <summary>
    /// 附着到活动窗口，并在 Content.Loaded 后绑定 XamlRoot。
    /// </summary>
    /// <param name="window">
    /// 登录窗或主窗。
    /// </param>
    void Attach(Window window);

    /// <summary>
    /// 显示成功提示（统一消息框，点确定关闭）。
    /// </summary>
    /// <param name="title">
    /// 调用方主题键，仅在正文为空时显示；窗口标题统一为提示或注意。
    /// </param>
    /// <param name="message">
    /// 正文。首行为主要信息，其余行作为明细。
    /// </param>
    /// <param name="note">
    /// 注意事项，以红色显示在正文下方；可空。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    Task ShowInfoAsync(string title, string message, string? note = null);

    /// <summary>
    /// 显示错误提示（统一消息框，点确定关闭）。
    /// </summary>
    /// <param name="title">
    /// 失败的操作，作为正文首行；窗口标题统一为警告或注意。
    /// </param>
    /// <param name="message">
    /// 正文。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    Task ShowErrorAsync(string title, string message);

    /// <summary>
    /// 显示警告提示，用于操作已执行但存在错误的情况。
    /// </summary>
    /// <param name="title">
    /// 调用方主题键，仅在正文为空时显示。
    /// </param>
    /// <param name="message">
    /// 正文。首行为主要信息，其余行作为明细。
    /// </param>
    /// <param name="errors">
    /// 错误明细，逐行以红色显示在明细下方；可空。
    /// </param>
    /// <param name="note">
    /// 注意事项，以红色显示在正文下方；可空。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    /// <remarks>
    /// 窗口标题固定为警告。
    /// </remarks>
    Task ShowWarningAsync(string title, string message, string? errors = null, string? note = null);

    /// <summary>
    /// 显示确认对话框。
    /// </summary>
    /// <param name="title">
    /// 动作键，窗口标题据此统一为删除、导入、同步或警告。
    /// </param>
    /// <param name="message">
    /// 正文。
    /// </param>
    /// <param name="primaryButtonText">
    /// 确认按钮文案。
    /// </param>
    /// <param name="closeButtonText">
    /// 取消按钮文案。
    /// </param>
    /// <param name="note">
    /// 注意事项，以红色显示在正文下方；可空。
    /// </param>
    /// <returns>
    /// 用户点确认则为 true；取消或无法显示则为 false。
    /// </returns>
    Task<bool> ConfirmAsync(
        string title,
        string message,
        string primaryButtonText = "ui.text.confirm.confirm",
        string closeButtonText = "ui.text.cancel.label",
        string? note = null);

    /// <summary>
    /// 显示字段录入对话框。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="fields">
    /// 字段列表。
    /// </param>
    /// <param name="primaryButtonText">
    /// 保存按钮文案。
    /// </param>
    /// <param name="closeButtonText">
    /// 取消按钮文案。
    /// </param>
    /// <returns>
    /// 用户点保存则返回各字段当前值；取消或无法显示则为 null。
    /// </returns>
    Task<IReadOnlyList<string>?> PromptFieldsAsync(
        string title,
        IReadOnlyList<TaktDialogField> fields,
        string primaryButtonText = "ui.text.save.message",
        string closeButtonText = "ui.text.cancel.label");

    /// <summary>
    /// 显示穿梭框对话框（未选中 / 已选中；主按钮=保存，关闭=取消）。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="subject">
    /// 当前对象说明。
    /// </param>
    /// <param name="items">
    /// 全部可选项目。
    /// </param>
    /// <param name="selectedKeys">
    /// 初始已选中编码。
    /// </param>
    /// <param name="requireSelection">
    /// true=保存前至少选择一项。
    /// </param>
    /// <param name="primaryButtonText">
    /// 保存按钮文案。
    /// </param>
    /// <param name="closeButtonText">
    /// 取消按钮文案。
    /// </param>
    /// <param name="requireSelectionMessage">
    /// 未选中任何项时的提示键。
    /// </param>
    /// <returns>
    /// 用户点保存则返回已选中编码；取消或无法显示则为 null。
    /// </returns>
    /// <remarks>
    /// 左侧为未选中，右侧为已选中。移入、移出在两侧之间移动。
    /// </remarks>
    Task<IReadOnlyList<string>?> PromptTransferAsync(
        string title,
        string subject,
        IReadOnlyList<TaktTransferItem> items,
        IReadOnlyList<string> selectedKeys,
        bool requireSelection = false,
        string primaryButtonText = "ui.text.save.message",
        string closeButtonText = "ui.text.cancel.label",
        string requireSelectionMessage = "ui.text.selectatleastonerole.message");

    /// <summary>
    /// 显示导入对话框。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="message">
    /// 说明文字。
    /// </param>
    /// <returns>
    /// 模板下载、上传或取消。无法显示时视为取消。
    /// </returns>
    /// <remarks>
    /// 次按钮为模板下载，主按钮为上传，关闭按钮为取消。
    /// </remarks>
    Task<TaktImportDialogChoice> ShowImportAsync(string title, string message);

    /// <summary>
    /// 显示导出对话框。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="message">
    /// 说明文字。
    /// </param>
    /// <param name="allCount">
    /// 全部记录行数。
    /// </param>
    /// <param name="currentCount">
    /// 当前页行数。
    /// </param>
    /// <returns>
    /// 全部、当前或取消。无法显示或点取消时视为取消。
    /// </returns>
    /// <remarks>
    /// 主按钮为全部(行数)，次按钮为当前(行数)，另有取消按钮。
    /// </remarks>
    Task<TaktExportDialogChoice> ShowExportAsync(string title, string message, int allCount, int currentCount);
}

/// <summary>
/// 导入对话框的选择结果。
/// </summary>
/// <remarks>
/// Cancel=0 取消或无法显示；DownloadTemplate=1 模板下载；Upload=2 上传。
/// </remarks>
public enum TaktImportDialogChoice
{
    /// <summary>
    /// 取消或无法显示对话框。
    /// </summary>
    Cancel = 0,

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    DownloadTemplate = 1,

    /// <summary>
    /// 选择文件并上传导入。
    /// </summary>
    Upload = 2
}

/// <summary>
/// 导出对话框的选择结果。
/// </summary>
/// <remarks>
/// Cancel=0 取消或无法显示；All=1 导出全部；Current=2 导出当前页。
/// </remarks>
public enum TaktExportDialogChoice
{
    /// <summary>
    /// 取消或无法显示对话框。
    /// </summary>
    Cancel = 0,

    /// <summary>
    /// 导出全部记录。
    /// </summary>
    All = 1,

    /// <summary>
    /// 导出当前页记录。
    /// </summary>
    Current = 2
}
