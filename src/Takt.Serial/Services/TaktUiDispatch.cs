// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktUiDispatch.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：把 Hangfire 工作线程上的界面更新送回登录时所在的 UI 线程。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Dispatching;

namespace Takt.Serial.Services;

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
