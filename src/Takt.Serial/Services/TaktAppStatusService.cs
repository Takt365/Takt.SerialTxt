// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktAppStatusService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口状态栏左侧动态执行状态实现。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text;
using Serilog;
using Takt.Models.Security;
using Takt.Serial.Localization;

namespace Takt.Serial.Services;

/// <summary>
/// 应用状态栏实现（单例）。
/// </summary>
public sealed class TaktAppStatusService : ITaktAppStatusService
{
    /// <summary>
    /// 状态栏左侧文案最大字数。
    /// </summary>
    public const int StatusBarMaxLength = 40;

    /// <summary>
    /// 状态栏原始文案。
    /// </summary>
    /// <remarks>
    /// 保存翻译键或已写好的短句。界面先翻译再按 40 字截断，避免把键名截断后无法翻译。
    /// </remarks>
    public string Message { get; private set; } = "ui.text.ready.message";

    /// <summary>
    /// 完整状态文案（界面悬停 / 详情）。
    /// </summary>
    public string DetailMessage { get; private set; } = "ui.text.ready.message";

    /// <summary>
    /// 状态变更。
    /// </summary>
    public event EventHandler? Changed;

    /// <summary>
    /// 写入状态。message 保存翻译键或状态提示；detail 为完整说明（界面悬停）。
    /// detail 为空时与 message 相同。显示层翻译后再截到 40 字。日志按当前语言写入译文。
    /// </summary>
    /// <param name="message">
    /// 状态栏文案或翻译键。
    /// </param>
    /// <param name="detail">
    /// 完整说明；空则与 message 相同。
    /// </param>
    public void Set(string message, string? detail = null)
    {
        var status = TaktStringHelper.IsNullOrWhiteSpace(message) ? "ui.text.ready.message" : Normalize(message);
        status = TaktSecretSanitizer.Mask(status);

        var full = TaktStringHelper.IsNullOrWhiteSpace(detail)
            ? status
            : TaktSecretSanitizer.Mask(Normalize(detail));

        Message = status;
        DetailMessage = full;

        Log.Information("状态：{Status}；详情：{StatusDetail}", TaktLocalizer.T(Message), TaktLocalizer.T(DetailMessage));
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// 把已翻译的状态栏文案截到最大字数。
    /// </summary>
    /// <param name="text">
    /// 原始文案。
    /// </param>
    /// <param name="maxLength">
    /// 最大字数。
    /// </param>
    /// <returns>
    /// 截断后的状态栏文案。
    /// </returns>
    public static string TruncateForStatusBar(string? text, int maxLength = StatusBarMaxLength)
    {
        if (maxLength < 1)
            maxLength = 1;

        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = Normalize(text);
        if (text.Length <= maxLength)
            return text;

        if (maxLength == 1)
            return "…";

        return string.Concat(text.AsSpan(0, maxLength - 1), "…");
    }

    private static string Normalize(string text)
    {
        var sb = new StringBuilder(text.Length);
        var pendingSpace = false;
        foreach (var ch in text.Trim())
        {
            if (ch is '\r' or '\n' or '\t')
            {
                pendingSpace = sb.Length > 0;
                continue;
            }

            if (char.IsWhiteSpace(ch))
            {
                pendingSpace = sb.Length > 0;
                continue;
            }

            if (pendingSpace)
            {
                sb.Append(' ');
                pendingSpace = false;
            }

            sb.Append(ch);
        }

        return sb.ToString();
    }
}
