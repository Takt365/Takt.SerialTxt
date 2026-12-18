using Microsoft.UI.Xaml;
using Microsoft.Windows.Storage.Pickers;
using Takt.Infrastructure.Config;
using Takt.Models.Security;

namespace Takt.Wpf.Helpers;

/// <summary>
/// 登录成功后选择数据根目录，并解析/创建其下 DownFile、BackFile。
/// </summary>
public static class TaktDataRootHelper
{
    public static Task<string?> PickRootAsync(Window window, string? preferredStartFolder = null)
        => PickRootAsync(window.AppWindow.Id, preferredStartFolder);

    public static async Task<string?> PickRootAsync(Microsoft.UI.WindowId windowId, string? preferredStartFolder = null)
    {
        var picker = new FolderPicker(windowId)
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            ViewMode = PickerViewMode.List,
            CommitButtonText = "确定",
            Title = "选择数据根目录"
        };

        var start = preferredStartFolder?.Trim();
        if (string.IsNullOrWhiteSpace(start) || !Directory.Exists(start))
            start = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (!string.IsNullOrWhiteSpace(start) && Directory.Exists(start))
            picker.SuggestedFolder = Path.GetFullPath(start);

        var result = await picker.PickSingleFolderAsync();
        return result?.Path;
    }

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
        if (string.IsNullOrWhiteSpace(rootPath))
        {
            error = "请选择数据根目录。";
            return false;
        }

        try
        {
            var root = Path.GetFullPath(rootPath.Trim());
            Directory.CreateDirectory(root);
            var download = Path.Combine(root, "DownFile");
            var backup = Path.Combine(root, "BackFile");
            Directory.CreateDirectory(download);
            Directory.CreateDirectory(backup);
            rootDirectory = root;
            downloadDirectory = download;
            backupDirectory = backup;
            return true;
        }
        catch (Exception ex)
        {
            error = "目录无效：" + TaktSecretSanitizer.Mask(ex.Message);
            return false;
        }
    }

    public static void SaveDirs(string rootDirectory, string downloadDirectory, string backupDirectory)
        => TaktXmlConfig.SaveDirs(rootDirectory, downloadDirectory, backupDirectory);

    public static string? LoadSavedRootOrNull()
        => TaktXmlConfig.TryLoadDirs(out var root, out _, out _) ? root : null;

    /// <summary>
    /// 读取已保存目录并确保根下 DownFile / BackFile 可用。无记录或无效时返回 false。
    /// </summary>
    public static bool TryLoadSaved(
        out string rootDirectory,
        out string downloadDirectory,
        out string backupDirectory,
        out string error)
    {
        rootDirectory = string.Empty;
        downloadDirectory = string.Empty;
        backupDirectory = string.Empty;
        error = string.Empty;
        if (!TaktXmlConfig.TryLoadDirs(out var root, out _, out _))
        {
            error = "尚未选择数据根目录。";
            return false;
        }

        return TryApply(root, out rootDirectory, out downloadDirectory, out backupDirectory, out error);
    }
}
