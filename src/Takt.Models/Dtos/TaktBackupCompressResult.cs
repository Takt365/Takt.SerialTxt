namespace Takt.Models.Dtos;

/// <summary>
/// 一次 BackFile 按月压缩的汇总。
/// </summary>
public sealed class TaktBackupCompressResult
{
    public List<string> ZipFiles { get; } = [];

    public string Message { get; set; } = string.Empty;

    /// <summary>已有处理在执行，本次没有开始。</summary>
    public bool Skipped { get; set; }
}
