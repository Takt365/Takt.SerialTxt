// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktXmlConfig.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：XML 配置读写契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================
using Takt.Models.Options;

namespace Takt.Models.Ports;

/// <summary>
/// XML 配置读写。
/// </summary>
public interface ITaktXmlConfig
{
    /// <summary>
    /// FTP 配置文件路径。
    /// </summary>
    string FtpSettingPath { get; }

    /// <summary>
    /// 读取 FTP 配置。
    /// </summary>
    /// <returns>
    /// FTP 配置。
    /// </returns>
    TaktFtpOptions LoadFtp();

    /// <summary>
    /// 读取定时任务配置。
    /// </summary>
    /// <param name="task">
    /// 定时任务配置。
    /// </param>
    /// <returns>
    /// 读取成功为 true。
    /// </returns>
    bool TryLoadTask(out TaktTaskOptions task);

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
    bool TryLoadDirs(out string rootDirectory, out string downloadDirectory, out string backupDirectory);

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
    void SaveDirs(string rootDirectory, string downloadDirectory, string backupDirectory);

    /// <summary>
    /// 保存定时任务配置。
    /// </summary>
    /// <param name="task">
    /// 定时任务配置。
    /// </param>
    void SaveTask(TaktTaskOptions task);
}
