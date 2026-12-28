// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktSerialOptions.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：成品序号本地目录。对应 appsettings.json 的 Serial；登录成功后选数据根目录，解析为根\DownFile、根\BackFile，写入本对象与 SerialTxtDirs.xml。 下载/上传文件名固定；备份为 yyyyMMddHHmm_task_ 或 yyyyMMddHHmm_manual_ 前缀。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Options;

/// <summary>
/// 成品序号本地目录。对应 appsettings.json 的 Serial；登录成功后选数据根目录，解析为根\DownFile、根\BackFile，写入本对象与 SerialTxtDirs.xml。
/// 下载/上传文件名固定；备份为 yyyyMMddHHmm_task_ 或 yyyyMMddHHmm_manual_ 前缀。
/// </summary>
public sealed class TaktSerialOptions
{
    /// <summary>
    /// 配置节名。
    /// </summary>
    public const string SectionName = "Serial";

    /// <summary>
    /// 上传文件名。默认 sndta.txt。
    /// </summary>
    public string FileName { get; set; } = "sndta.txt";
    /// <summary>
    /// 下载目录。
    /// </summary>

    public string DownloadDirectory { get; set; } = string.Empty;
    /// <summary>
    /// 备份目录。
    /// </summary>

    public string BackupDirectory { get; set; } = string.Empty;

    /// <summary>
    /// 解析下载目录。
    /// </summary>
    /// <returns>
    /// 已配置目录，否则为程序目录下 DownFile。
    /// </returns>
    public string ResolveDownloadDirectory()
        => ResolveDirectory(DownloadDirectory, "DownFile");

    /// <summary>
    /// 解析备份目录。
    /// </summary>
    /// <returns>
    /// 已配置目录，否则为程序目录下 BackFile。
    /// </returns>
    public string ResolveBackupDirectory()
        => ResolveDirectory(BackupDirectory, "BackFile");

    /// <summary>
    /// 解析上传文件名。
    /// </summary>
    /// <returns>
    /// 文件名；空则 sndta.txt。
    /// </returns>
    public string ResolveFileName()
        => TaktStringHelper.IsNullOrWhiteSpace(FileName) ? "sndta.txt" : Path.GetFileName(FileName.Trim());

    private static string ResolveDirectory(string configured, string folderName)
    {
        if (!TaktStringHelper.IsNullOrWhiteSpace(configured))
            return Takt.Models.Security.TaktPathGuard.RequireLocalPath(configured);

        return Path.Combine(AppContext.BaseDirectory, folderName);
    }
}
