// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktSerialRunDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：一次 成品序号处理的汇总。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 一次 成品序号处理的汇总。
/// </summary>
public sealed class TaktSerialRunDto
{
    /// <summary>
    /// 文件结果列表。
    /// </summary>
    public List<TaktSerialFileRunDto> Files { get; } = [];
    /// <summary>
    /// 状态栏文案。
    /// </summary>

    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 已有一次处理在执行，本次没有开始。
    /// </summary>
    public bool Skipped { get; set; }
}
