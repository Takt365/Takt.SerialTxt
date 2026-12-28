// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktSerialService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：成品序号：内部库展开后写 sndta.txt，再上传 FTP。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// 成品序号：内部库展开后写 sndta.txt，再上传 FTP。
/// </summary>
public interface ITaktSerialService
{
    /// <summary>
    /// 是否正在执行。
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// 定时执行。时段仍按当前时刻取当天上午或下午窗口。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 执行结果。
    /// </returns>
    TaktSerialRunDto Run(Action<string>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 手工执行。按所选开始、结束时间取源数据。
    /// </summary>
    /// <param name="rangeStart">
    /// 开始时间。
    /// </param>
    /// <param name="rangeEnd">
    /// 结束时间。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 执行结果。
    /// </returns>
    TaktSerialRunDto Run(DateTime rangeStart, DateTime rangeEnd, Action<string>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 定时压缩：把 BackFile 中早于当月的散备份打进 yyyyMM.zip。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    TaktBackupCompressDto CompressScheduled(Action<string>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 手工压缩：只压缩所选年月的散备份。
    /// </summary>
    /// <param name="year">
    /// 年。
    /// </param>
    /// <param name="month">
    /// 月。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    TaktBackupCompressDto CompressMonth(int year, int month, Action<string>? progress = null, CancellationToken cancellationToken = default);
}
