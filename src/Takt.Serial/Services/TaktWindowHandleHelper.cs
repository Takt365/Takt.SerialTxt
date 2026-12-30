// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktWindowHandleHelper.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：当前前台窗口 HWND，供 Storage Pickers 初始化。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.Services;

/// <summary>
/// 当前前台窗口 HWND（由 <see cref="Services.ITaktDialogService.Attach"/> 写入），供 Storage Picker 使用。
/// </summary>
public static class TaktWindowHandleHelper
{
    /// <summary>
    /// 当前活动窗口句柄。
    /// </summary>
    public static nint Hwnd { get; set; } = 0;
}
