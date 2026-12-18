namespace Takt.Models.Dtos;

/// <summary>
/// 一次 成品序号处理的汇总。
/// </summary>
public sealed class TaktSerialRunResult
{
    public List<TaktSerialFileResult> Files { get; } = [];

    public string Message { get; set; } = string.Empty;

    /// <summary>已有一次处理在执行，本次没有开始。</summary>
    public bool Skipped { get; set; }
}
