namespace Takt.Wpf.Services;

public interface ITaktAppStatusService
{
    /// <summary>状态栏文案（调用方保证 ≤40 字）。</summary>
    string Message { get; }

    /// <summary>完整详情（悬停 / 界面）。</summary>
    string DetailMessage { get; }

    event EventHandler? Changed;

    /// <summary>
    /// 写入状态。message 应为 ≤40 字的状态提示；detail 为完整说明（日志与界面悬停）。
    /// detail 为空时与 message 相同。
    /// </summary>
    void Set(string message, string? detail = null);
}
