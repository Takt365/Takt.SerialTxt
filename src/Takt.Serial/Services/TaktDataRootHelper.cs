// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktDataRootHelper.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：登录成功后选择数据根目录，并解析/创建其下 DownFile、BackFile。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.Windows.Storage.Pickers;
using Takt.Models.Ports;
using Takt.Models.Security;
using Takt.Serial.Localization;

namespace Takt.Serial.Services;

/// <summary>
/// 登录成功后选择数据根目录，并解析/创建其下 DownFile、BackFile。
/// </summary>
public static class TaktDataRootHelper
{
    /// <summary>
    /// 弹出文件夹选择，返回所选数据根目录。
    /// </summary>
    /// <param name="window">
    /// 所属窗口。
    /// </param>
    /// <param name="preferredStartFolder">
    /// 建议起始目录。
    /// </param>
    /// <returns>
    /// 所选路径；取消则为 null。
    /// </returns>
    public static Task<string?> PickRootAsync(Window window, string? preferredStartFolder = null)
        => PickRootAsync(window.AppWindow.Id, preferredStartFolder);

    /// <summary>
    /// 按窗口 Id 弹出文件夹选择，返回所选数据根目录。
    /// </summary>
    /// <param name="windowId">
    /// 窗口 Id。
    /// </param>
    /// <param name="preferredStartFolder">
    /// 建议起始目录。
    /// </param>
    /// <returns>
    /// 所选路径；取消则为 null。
    /// </returns>
    public static async Task<string?> PickRootAsync(Microsoft.UI.WindowId windowId, string? preferredStartFolder = null)
    {
        var picker = new FolderPicker(windowId)
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            ViewMode = PickerViewMode.List,
            CommitButtonText = TaktLocalizer.T("ui.text.ok2.message"),
            Title = TaktLocalizer.T("ui.text.selectdatarootdirectory.message")
        };

        var start = preferredStartFolder?.Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(start) || !Directory.Exists(start))
            start = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (!TaktStringHelper.IsNullOrWhiteSpace(start) && Directory.Exists(start))
            picker.SuggestedFolder = Takt.Models.Security.TaktPathGuard.RequireLocalPath(start);

        var result = await picker.PickSingleFolderAsync();
        return result?.Path;
    }

    /// <summary>
    /// 解析并创建根目录及其下 DownFile、BackFile。
    /// </summary>
    /// <param name="rootPath">
    /// 数据根目录。
    /// </param>
    /// <param name="rootDirectory">
    /// 规范化后的根目录。
    /// </param>
    /// <param name="downloadDirectory">
    /// DownFile 目录。
    /// </param>
    /// <param name="backupDirectory">
    /// BackFile 目录。
    /// </param>
    /// <param name="error">
    /// 失败原因。
    /// </param>
    /// <returns>
    /// 成功为 true。
    /// </returns>
    public static bool TryApply(
        string rootPath,
        out string rootDirectory,
        out string downloadDirectory,
        out string backupDirectory,
        out string error)
    {
        rootDirectory = string.Empty;
        downloadDirectory = string.Empty;
        backupDirectory = string.Empty;
        error = string.Empty;
        if (TaktStringHelper.IsNullOrWhiteSpace(rootPath))
        {
            error = "ui.text.pleaseselectadatarootdirectory.required";
            return false;
        }

        try
        {
            var root = Takt.Models.Security.TaktPathGuard.RequireLocalPath(rootPath);
            Directory.CreateDirectory(root);
            var download = Takt.Models.Security.TaktPathGuard.CombineInside(root, "DownFile");
            var backup = Takt.Models.Security.TaktPathGuard.CombineInside(root, "BackFile");
            Directory.CreateDirectory(download);
            Directory.CreateDirectory(backup);
            rootDirectory = root;
            downloadDirectory = download;
            backupDirectory = backup;
            return true;
        }
        catch (Exception ex)
        {
            error = "ui.text.invaliddirectory.invalid" + TaktSecretSanitizer.Mask(ex.Message);
            return false;
        }
    }

    /// <summary>
    /// 保存根目录、下载目录与备份目录。
    /// </summary>
    /// <param name="config">
    /// XML 配置。
    /// </param>
    /// <param name="rootDirectory">
    /// 数据根目录。
    /// </param>
    /// <param name="downloadDirectory">
    /// DownFile 目录。
    /// </param>
    /// <param name="backupDirectory">
    /// BackFile 目录。
    /// </param>
    public static void SaveDirs(ITaktXmlConfig config, string rootDirectory, string downloadDirectory, string backupDirectory)
        => config.SaveDirs(rootDirectory, downloadDirectory, backupDirectory);

    /// <summary>
    /// 读取已保存的数据根目录。
    /// </summary>
    /// <param name="config">
    /// XML 配置。
    /// </param>
    /// <returns>
    /// 已保存根目录；无记录则为 null。
    /// </returns>
    public static string? LoadSavedRootOrNull(ITaktXmlConfig config)
        => config.TryLoadDirs(out var root, out _, out _) ? root : null;

    /// <summary>
    /// 读取已保存目录并确保根下 DownFile / BackFile 可用。无记录或无效时返回 false。
    /// </summary>
    /// <param name="config">
    /// XML 配置。
    /// </param>
    public static bool TryLoadSaved(
        ITaktXmlConfig config,
        out string rootDirectory,
        out string downloadDirectory,
        out string backupDirectory,
        out string error)
    {
        rootDirectory = string.Empty;
        downloadDirectory = string.Empty;
        backupDirectory = string.Empty;
        error = string.Empty;
        if (!config.TryLoadDirs(out var root, out _, out _))
        {
            error = "ui.text.nodataroothasbeenselectedyet.message";
            return false;
        }

        return TryApply(root, out rootDirectory, out downloadDirectory, out backupDirectory, out error);
    }
}
