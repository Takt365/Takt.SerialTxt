// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktSerialReportService.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表按处理时段查询。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// 序号报表。
/// </summary>
/// <remarks>
/// 查询时段与处理时段相同：上午 080000–133000，下午 133001–235959。
/// </remarks>
public interface ITaktSerialReportService
{
    /// <summary>
    /// 按日期和上午或下午查询已处理序号。
    /// </summary>
    /// <param name="date">
    /// 查询日期。
    /// </param>
    /// <param name="morning">
    /// true=上午时段，false=下午时段。
    /// </param>
    /// <returns>
    /// 该处理窗口内的定长序号行。
    /// </returns>
    IReadOnlyList<TaktSerialTxtDto> Query(DateTime date, bool morning);

    /// <summary>
    /// 当前时刻是否落在上午处理窗口。
    /// </summary>
    /// <param name="now">
    /// 当前时间。
    /// </param>
    /// <returns>
    /// 08:00 之后且 13:30 之前为 true，边界时刻为 false。
    /// </returns>
    bool IsMorningWindow(DateTime now);
}
