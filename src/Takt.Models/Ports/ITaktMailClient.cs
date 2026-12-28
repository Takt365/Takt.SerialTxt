// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktMailClient.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件通知契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Ports;

/// <summary>
/// 邮件通知客户端。
/// </summary>
public interface ITaktMailClient
{
    /// <summary>
    /// 每个文件上传成功后的完成报告。
    /// </summary>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <param name="rowCount">
    /// 行数。
    /// </param>
    /// <param name="inserted">
    /// 新增数。
    /// </param>
    /// <param name="updated">
    /// 更新数。
    /// </param>
    /// <param name="elapsed">
    /// 耗时。
    /// </param>
    /// <param name="ftpUploaded">
    /// 是否已上传 FTP。
    /// </param>
    /// <param name="remoteOverwritten">
    /// 远程已存在同名文件，已先删除再上传。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendCompletion(string fileName, int rowCount, int inserted, int updated, TimeSpan elapsed, bool ftpUploaded = true, bool remoteOverwritten = false);

    /// <summary>
    /// FTP 连接失败通知。
    /// </summary>
    /// <param name="detail">
    /// 失败详情。
    /// </param>
    /// <param name="elapsed">
    /// 耗时。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendFtpConnectFailed(string detail, TimeSpan elapsed);

    /// <summary>
    /// 压缩成功通知。
    /// </summary>
    /// <param name="triggerLabel">
    /// 触发方式。
    /// </param>
    /// <param name="backupDir">
    /// 备份目录。
    /// </param>
    /// <param name="zipFiles">
    /// 压缩文件。
    /// </param>
    /// <param name="elapsed">
    /// 耗时。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendCompressSuccess(string triggerLabel, string backupDir, IReadOnlyList<string> zipFiles, TimeSpan elapsed);

    /// <summary>
    /// 压缩失败通知。
    /// </summary>
    /// <param name="triggerLabel">
    /// 触发方式。
    /// </param>
    /// <param name="backupDir">
    /// 备份目录。
    /// </param>
    /// <param name="detail">
    /// 失败详情。
    /// </param>
    /// <param name="elapsed">
    /// 耗时。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendCompressFailure(string triggerLabel, string backupDir, string detail, TimeSpan elapsed);

    /// <summary>
    /// 处理失败通知。
    /// </summary>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <param name="detail">
    /// 失败详情。
    /// </param>
    /// <param name="elapsed">
    /// 耗时。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendProcessError(string fileName, string detail, TimeSpan elapsed);

    /// <summary>
    /// 目录为空通知。
    /// </summary>
    /// <param name="ftpElapsedMs">
    /// FTP 耗时毫秒。
    /// </param>
    /// <param name="ftpHost">
    /// FTP 主机。
    /// </param>
    /// <param name="remoteDir">
    /// 远端目录。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendEmptyDirectory(int ftpElapsedMs, string ftpHost, string remoteDir);

    /// <summary>
    /// 缺少文件通知。
    /// </summary>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <param name="remoteInventory">
    /// 远端清单。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendMissingFile(string fileName, string remoteInventory);

    /// <summary>
    /// 设变新增通知。
    /// </summary>
    /// <param name="subjectCodes">
    /// 设变号。
    /// </param>
    /// <returns>
    /// 空串表示成功；非空为失败原因。
    /// </returns>
    string SendNewEcn(string subjectCodes);
}
