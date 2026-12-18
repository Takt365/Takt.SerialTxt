using Takt.Models.Dtos;

namespace Takt.Services.Interfaces;

/// <summary>
/// 成品序号：内部库展开后写 sndta.txt，再上传 FTP。
/// </summary>
public interface ITaktSerialService
{
    bool IsRunning { get; }

    /// <summary>定时执行。时段仍按当前时刻取当天上午或下午窗口。</summary>
    TaktSerialRunResult Run(Action<string>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>手工执行。按所选开始、结束时间取源数据。</summary>
    TaktSerialRunResult Run(DateTime rangeStart, DateTime rangeEnd, Action<string>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>定时压缩：把 BackFile 中早于当月的散备份打进 yyyyMM.zip。</summary>
    TaktBackupCompressResult CompressScheduled(Action<string>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>手工压缩：只压缩所选年月的散备份。</summary>
    TaktBackupCompressResult CompressMonth(int year, int month, Action<string>? progress = null, CancellationToken cancellationToken = default);
}
