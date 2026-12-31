// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktImportSummary.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：导入结果汇总：总数、新增、更新、错误。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Serial.Localization;
using Takt.Serial.Services;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 导入结果汇总。
/// </summary>
/// <remarks>
/// Total 为数据行总数，不含表头。
/// Errors 为失败行数。
/// </remarks>
public sealed class TaktImportSummary
{
    /// <summary>
    /// 错误明细最多保留行数。
    /// </summary>
    /// <remarks>
    /// 超过 20 行只计数，不再追加明细。
    /// </remarks>
    private const int MaxErrorLines = 20;

    /// <summary>
    /// 数据行总数。
    /// </summary>
    /// <remarks>
    /// 等于新增、更新与错误之和。
    /// </remarks>
    public int Total { get; set; }

    /// <summary>
    /// 新增行数。
    /// </summary>
    /// <remarks>
    /// 库中原先不存在的记录。
    /// </remarks>
    public int Inserted { get; set; }

    /// <summary>
    /// 更新行数。
    /// </summary>
    /// <remarks>
    /// 库中已存在并写回的记录。
    /// </remarks>
    public int Updated { get; set; }

    /// <summary>
    /// 错误行数。
    /// </summary>
    /// <remarks>
    /// 单行失败不中断后续行。
    /// </remarks>
    public int Errors { get; set; }

    /// <summary>
    /// 错误明细。
    /// </summary>
    /// <remarks>
    /// 最多保留 20 行，格式为「第 N 行：原因」。
    /// </remarks>
    public List<string> ErrorLines { get; } = [];

    /// <summary>
    /// 记一条新增。
    /// </summary>
    /// <remarks>
    /// Total 与 Inserted 同时加 1。
    /// </remarks>
    public void AddInserted()
    {
        Total++;
        Inserted++;
    }

    /// <summary>
    /// 记一条更新。
    /// </summary>
    /// <remarks>
    /// Total 与 Updated 同时加 1。
    /// </remarks>
    public void AddUpdated()
    {
        Total++;
        Updated++;
    }

    /// <summary>
    /// 记一条错误。
    /// </summary>
    /// <param name="lineNumber">
    /// Excel 行号。
    /// </param>
    /// <param name="message">
    /// 错误原因。
    /// </param>
    /// <remarks>
    /// Total 与 Errors 同时加 1。
    /// </remarks>
    public void AddError(int lineNumber, string message)
    {
        Total++;
        Errors++;
        if (ErrorLines.Count < MaxErrorLines)
            ErrorLines.Add(TaktLocalizer.Fill("ui.text.importrowerror.fragment", ("row", lineNumber.ToString())) + message);
    }

    /// <summary>
    /// 生成导入结果正文。
    /// </summary>
    /// <returns>
    /// 共有、新增、更新、错误的明细文本。
    /// </returns>
    /// <remarks>
    /// 文案经 TaktLocalizer.T 取当前语言。
    /// </remarks>
    public string Format()
    {
        var text = TaktLocalizer.T("ui.text.intotal.message") + " " + Total + " " + TaktLocalizer.T("ui.text.importrecord.message")
            + Environment.NewLine
            + TaktLocalizer.T("ui.text.new.label") + " " + Inserted + " " + TaktLocalizer.T("ui.text.importrecord.message")
            + Environment.NewLine
            + TaktLocalizer.T("ui.text.updated.message") + " " + Updated + " " + TaktLocalizer.T("ui.text.importrecord.message")
            + Environment.NewLine
            + TaktLocalizer.T("ui.text.error.error") + " " + Errors + " " + TaktLocalizer.T("ui.text.importrecord.message");
        if (ErrorLines.Count == 0)
            return text;

        return text + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, ErrorLines);
    }

    /// <summary>
    /// 弹出导入结果。
    /// </summary>
    /// <param name="dialogs">
    /// 弹窗服务。
    /// </param>
    /// <param name="isUpload">
    /// 是否为上传；上传时首行改用上传文案。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    /// <remarks>
    /// 全部成功时标题为提示；存在错误时标题为警告，错误明细用红色显示。
    /// </remarks>
    public Task ShowAsync(ITaktDialogService dialogs, bool isUpload = false)
    {
        var action = isUpload ? "upload" : "import";
        var state = Errors == 0 ? "done.success" : Inserted + Updated == 0 ? "none.error" : "partial.error";
        var body = string.Join(
            Environment.NewLine,
            "ui.text.dialog" + action + state,
            "ui.text.dialogimporttotal.label：" + Total,
            "ui.text.dialogcreate.title：" + Inserted,
            "ui.text.updated.message：" + Updated,
            "ui.text.error.error：" + Errors);
        if (Errors == 0)
            return dialogs.ShowInfoAsync("ui.text.importresults.message", body);

        var errors = ErrorLines.Count == 0
            ? null
            : "ui.text.dialogimporterrors.label" + string.Concat(ErrorLines.Select(x => Environment.NewLine + "  " + x.ReplaceLineEndings(" ")));
        var note = TaktLocalizer.Fill("ui.text.msgimportfailedcount.message", ("count", Errors.ToString())) + Environment.NewLine + TaktLocalizer.T("ui.text.msgimportfixandretry.message");
        if (Errors > MaxErrorLines)
            note += Environment.NewLine + TaktLocalizer.Fill("ui.text.dialogimporterrorslimit.message", ("count", MaxErrorLines.ToString()));
        return dialogs.ShowWarningAsync("ui.text.importresults.message", body, errors, note);
    }
}
