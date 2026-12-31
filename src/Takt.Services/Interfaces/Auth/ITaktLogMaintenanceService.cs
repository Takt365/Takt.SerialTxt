// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktLogMaintenanceService.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：日志维护服务接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Enums;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 日志维护服务：执行日志定时入库与过期日志清理。
/// </summary>
public interface ITaktLogMaintenanceService
{
    /// <summary>
    /// 启动执行日志入库与过期日志清理。
    /// </summary>
    void Start();

    /// <summary>
    /// 统计待删除的日志条数。
    /// </summary>
    /// <param name="kind">
    /// 日志类别。
    /// </param>
    /// <param name="cutoff">
    /// 截止时间，只处理早于该时间的日志；为空时处理全部日志。
    /// </param>
    /// <returns>
    /// 日志条数。
    /// </returns>
    /// <remarks>
    /// 按 CreatedAt 判断，与自动清理口径一致，不受查询关键字影响。
    /// </remarks>
    Task<int> CountLogsAsync(TaktLogKind kind, DateTime? cutoff);

    /// <summary>
    /// 物理删除指定范围的日志。
    /// </summary>
    /// <param name="kind">
    /// 日志类别。
    /// </param>
    /// <param name="cutoff">
    /// 截止时间，只处理早于该时间的日志；为空时处理全部日志。
    /// </param>
    /// <returns>
    /// 删除条数。
    /// </returns>
    /// <remarks>
    /// 按 CreatedAt 判断，与自动清理口径一致，不受查询关键字影响。
    /// </remarks>
    Task<int> DeleteLogsAsync(TaktLogKind kind, DateTime? cutoff);
}
