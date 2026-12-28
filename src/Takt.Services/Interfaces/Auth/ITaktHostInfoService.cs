// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktHostInfoService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：采集当前计算机信息的服务契约。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Options;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 本机信息采集服务。
/// </summary>
public interface ITaktHostInfoService
{
    /// <summary>
    /// 获取当前计算机与登录会话快照。
    /// </summary>
    /// <returns>
    /// 本机身份快照。
    /// </returns>
    /// <remarks>
    /// 首次调用后进程内缓存，不含即时使用率。
    /// </remarks>
    TaktHostInfo GetCurrent();

    /// <summary>
    /// 采集 CPU、内存与硬盘即时使用率。
    /// </summary>
    /// <returns>
    /// 使用率快照。
    /// </returns>
    /// <remarks>
    /// 不走身份快照缓存。首次采集 CPU 时会间隔取样。
    /// </remarks>
    TaktHostUsage GetUsage();

    /// <summary>
    /// 采集显卡与打印机清单。
    /// </summary>
    /// <returns>
    /// 设备清单。
    /// </returns>
    /// <remarks>
    /// WMI 失败时返回空列表。
    /// </remarks>
    TaktHostDevices GetDevices();

    /// <summary>
    /// 采集本机全部主机信息。
    /// </summary>
    /// <returns>
    /// 主机清单。
    /// </returns>
    TaktHostInventory GetInventory();
}
