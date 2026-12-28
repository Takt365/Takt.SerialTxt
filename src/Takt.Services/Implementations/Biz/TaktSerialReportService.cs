// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktSerialReportService.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表按处理时段读取 DTASSET_SCANNER_UP 定长行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Models.Dtos.Auth;
using Takt.Models.Entities.Auth;
using Takt.Models.Options;
using Takt.Models.Repositories;
using Takt.Services.Interfaces.Biz;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 序号报表服务。
/// </summary>
/// <remarks>
/// 读取范围使用 TaktSerialRunService.WindowForDate，与定时处理窗口一致。
/// </remarks>
public sealed class TaktSerialReportService : ITaktSerialReportService
{
    /// <summary>
    /// 成品序号仓储。
    /// </summary>
    private readonly ITaktRepository<TaktSerialTxt> _repository;

    /// <summary>
    /// 数据库配置。
    /// </summary>
    private readonly TaktDbOptions _dbOptions;

    /// <summary>
    /// 构造序号报表服务。
    /// </summary>
    /// <param name="repository">
    /// 成品序号仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktSerialReportService(ITaktRepository<TaktSerialTxt> repository, TaktDbOptions dbOptions)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
    }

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
    public IReadOnlyList<TaktSerialTxtDto> Query(DateTime date, bool morning)
    {
        var (start, end) = TaktSerialRunService.WindowForDate(date, morning);
        return TaktSndtaFile.Query(_repository, _dbOptions.DbType, start, end).Adapt<List<TaktSerialTxtDto>>();
    }

    /// <summary>
    /// 当前时刻是否落在上午处理窗口。
    /// </summary>
    /// <param name="now">
    /// 当前时间。
    /// </param>
    /// <returns>
    /// 08:00 之后且 13:30 之前为 true，边界时刻为 false。
    /// </returns>
    public bool IsMorningWindow(DateTime now)
        => TaktSerialRunService.ResolveWindow(now).Morning;
}
