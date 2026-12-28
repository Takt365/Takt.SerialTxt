// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Biz
// 文件名称：TaktSerialFileRunDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：一次成品序号处理中 sndta.txt 的结果。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Biz;

/// <summary>
/// 一次成品序号处理中 sndta.txt 的结果。
/// </summary>
public sealed class TaktSerialFileRunDto
{
    /// <summary>
    /// 处理文件名。
    /// </summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>
    /// 处理状态。
    /// </summary>
    /// <remarks>
    /// 成功 / 跳过 / 失败。
    /// </remarks>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// 源表或写出行数。
    /// </summary>
    public int RowCount { get; init; } = 0;

    /// <summary>
    /// 新增行数。
    /// </summary>
    public int Inserted { get; init; } = 0;

    /// <summary>
    /// 更新行数。
    /// </summary>
    public int Updated { get; init; } = 0;

    /// <summary>
    /// 本地备份路径。
    /// </summary>
    public string BackupPath { get; init; } = string.Empty;

    /// <summary>
    /// 结果说明。
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 界面汇总文案。
    /// </summary>
    public string Summary
        => TaktUiRuntime.Fill(
            "ui.text.statusfilenamerowrowcountexpandinsertedba7fc54.message",
            ("Status", TaktUiRuntime.T(Status)),
            ("FileName", FileName),
            ("RowCount", RowCount.ToString()),
            ("Inserted", Inserted.ToString()),
            ("BackupPath", BackupPath),
            ("Message", TaktUiRuntime.T(Message)));
}
