// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces
// 文件名称：ITaktHostInfoService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：采集当前计算机信息的服务契约。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Options;

namespace Takt.Services.Interfaces;

/// <summary>
/// 本机信息采集服务。
/// </summary>
public interface ITaktHostInfoService
{
    /// <summary>
    /// 获取当前计算机与登录会话快照。
    /// </summary>
    TaktHostInfo GetCurrent();
}
