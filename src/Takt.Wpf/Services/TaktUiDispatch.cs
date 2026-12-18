using Microsoft.UI.Dispatching;

namespace Takt.Wpf.Services;

/// <summary>
/// 把 Hangfire 工作线程上的界面更新送回登录时所在的 UI 线程。
/// </summary>
public sealed class TaktUiDispatch
{
    private DispatcherQueue? _queue;

    public void Capture()
    {
        _queue = DispatcherQueue.GetForCurrentThread();
    }

    public void Post(Action action)
    {
        if (_queue is null || _queue.HasThreadAccess)
        {
            action();
            return;
        }

        _queue.TryEnqueue(() => action());
    }
}
