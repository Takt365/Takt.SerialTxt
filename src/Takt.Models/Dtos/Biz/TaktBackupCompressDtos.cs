// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktBackupCompressDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：一次 BackFile 按月压缩的汇总。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 一次 BackFile 按月压缩的汇总。
/// </summary>
public sealed class TaktBackupCompressDto
{
    /// <summary>
    /// 本次生成的压缩包路径。
    /// </summary>
    public List<string> ZipFiles { get; } = [];
    /// <summary>
    /// 状态栏文案。
    /// </summary>

    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 已有处理在执行，本次没有开始。
    /// </summary>
    public bool Skipped { get; set; }
}
