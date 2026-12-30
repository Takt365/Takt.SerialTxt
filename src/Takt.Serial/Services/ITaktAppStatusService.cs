// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：ITaktAppStatusService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口状态栏左侧动态执行状态。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.Services;

/// <summary>
/// 应用状态栏（左侧动态文案）。
/// </summary>
public interface ITaktAppStatusService
{
    /// <summary>
    /// 状态栏原始文案。
    /// </summary>
    /// <remarks>
    /// 保存翻译键或已写好的短句。界面先翻译再截断显示。
    /// </remarks>
    string Message { get; }

    /// <summary>
    /// 完整状态文案（界面悬停 / 详情）。
    /// </summary>
    string DetailMessage { get; }

    /// <summary>
    /// 状态变更。
    /// </summary>
    event EventHandler? Changed;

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
    void Set(string message, string? detail = null);
}
