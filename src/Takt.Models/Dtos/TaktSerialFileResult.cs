namespace Takt.Models.Dtos;

/// <summary>
/// 一次成品序号处理中 sndta.txt 的结果。
/// </summary>
public sealed class TaktSerialFileResult
{
    public string FileName { get; init; } = string.Empty;

    /// <summary>成功 / 跳过 / 失败。</summary>
    public string Status { get; init; } = string.Empty;

    public int RowCount { get; init; }

    public int Inserted { get; init; }

    public int Updated { get; init; }

    public string BackupPath { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public string Summary
        => $"{Status}  {FileName}  行 {RowCount}  展开 {Inserted}  {BackupPath}  {Message}";
}
