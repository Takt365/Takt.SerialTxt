// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktFtpClient.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：FTP 客户端契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================
using Takt.Models.Options;

namespace Takt.Models.Ports;

/// <summary>
/// FTP 客户端。
/// </summary>
public interface ITaktFtpClient
{
    /// <summary>
    /// 测试 FTP 连接。
    /// </summary>
    /// <param name="options">
    /// FTP 配置。
    /// </param>
    /// <returns>
    /// 连接结果说明。
    /// </returns>
    string TestConnection(TaktFtpOptions options);

    /// <summary>
    /// 列出远端文件。
    /// </summary>
    /// <param name="options">
    /// FTP 配置。
    /// </param>
    /// <returns>
    /// 远端文件名。
    /// </returns>
    IReadOnlyList<string> ListFiles(TaktFtpOptions options);

    /// <summary>
    /// 下载远端文件。
    /// </summary>
    /// <param name="options">
    /// FTP 配置。
    /// </param>
    /// <param name="remoteFileName">
    /// 远端文件名。
    /// </param>
    /// <param name="localPath">
    /// 本地路径。
    /// </param>
    void Download(TaktFtpOptions options, string remoteFileName, string localPath);

    /// <summary>
    /// 上传本地文件。
    /// </summary>
    /// <param name="options">
    /// FTP 配置。
    /// </param>
    /// <param name="localPath">
    /// 本地路径。
    /// </param>
    /// <returns>
    /// 上传成功为 true。
    /// </returns>
    bool Upload(TaktFtpOptions options, string localPath);

    /// <summary>
    /// 删除远端文件。
    /// </summary>
    /// <param name="options">
    /// FTP 配置。
    /// </param>
    /// <param name="remoteFileName">
    /// 远端文件名。
    /// </param>
    void Delete(TaktFtpOptions options, string remoteFileName);
}
