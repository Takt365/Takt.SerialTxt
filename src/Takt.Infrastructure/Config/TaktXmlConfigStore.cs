// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Config
// 文件名称：TaktXmlConfigStore.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：XML 配置读写实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================
using Takt.Models.Options;
using Takt.Models.Ports;

namespace Takt.Infrastructure.Config;

/// <summary>
/// XML 配置读写实现。
/// </summary>
public sealed class TaktXmlConfigStore : ITaktXmlConfig
{
    /// <summary>
    /// FTP 配置文件路径。
    /// </summary>
    public string FtpSettingPath => TaktXmlConfig.FtpSettingPath;

    /// <summary>
    /// 读取 FTP 配置。
    /// </summary>
    /// <returns>
    /// FTP 配置。
    /// </returns>
    public TaktFtpOptions LoadFtp() => TaktXmlConfig.LoadFtp();

    /// <summary>
    /// 读取定时任务配置。
    /// </summary>
    /// <param name="task">
    /// 定时任务配置。
    /// </param>
    /// <returns>
    /// 读取成功为 true。
    /// </returns>
    public bool TryLoadTask(out TaktTaskOptions task) => TaktXmlConfig.TryLoadTask(out task);

    /// <summary>
    /// 读取目录配置。
    /// </summary>
    /// <param name="rootDirectory">
    /// 数据根目录。
    /// </param>
    /// <param name="downloadDirectory">
    /// 下载目录。
    /// </param>
    /// <param name="backupDirectory">
    /// 备份目录。
    /// </param>
    /// <returns>
    /// 读取成功为 true。
    /// </returns>
    public bool TryLoadDirs(out string rootDirectory, out string downloadDirectory, out string backupDirectory)
        => TaktXmlConfig.TryLoadDirs(out rootDirectory, out downloadDirectory, out backupDirectory);

    /// <summary>
    /// 保存目录配置。
    /// </summary>
    /// <param name="rootDirectory">
    /// 数据根目录。
    /// </param>
    /// <param name="downloadDirectory">
    /// 下载目录。
    /// </param>
    /// <param name="backupDirectory">
    /// 备份目录。
    /// </param>
    public void SaveDirs(string rootDirectory, string downloadDirectory, string backupDirectory)
        => TaktXmlConfig.SaveDirs(rootDirectory, downloadDirectory, backupDirectory);

    /// <summary>
    /// 保存定时任务配置。
    /// </summary>
    /// <param name="task">
    /// 定时任务配置。
    /// </param>
    public void SaveTask(TaktTaskOptions task) => TaktXmlConfig.SaveTask(task);
}
