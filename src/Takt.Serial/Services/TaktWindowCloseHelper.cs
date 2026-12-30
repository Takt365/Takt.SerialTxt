// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktWindowCloseHelper.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：安全关闭 Window（已关闭时仅记 Debug 日志）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Serilog;

namespace Takt.Serial.Services;

/// <summary>
/// Window 关闭辅助：目标已关闭时吞异常并写可追踪日志。
/// </summary>
public static class TaktWindowCloseHelper
{
    /// <summary>
    /// 尝试关闭窗口；窗口为 null 或已关闭时不向外抛。
    /// </summary>
    /// <param name="window">
    /// 待关闭窗口。
    /// </param>
    public static void TryClose(Window? window)
    {
        if (window is null)
            return;

        try
        {
            window.Close();
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "关闭窗口时忽略：目标可能已关闭");
        }
    }
}
