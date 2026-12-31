// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktAvatar.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：用户头像本地文件校验、入库复制与路径解析。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;

/// <summary>
/// 用户头像文件。
/// </summary>
/// <remarks>
/// 空路径表示使用默认图标。
/// 支持本地 svg、gif、png、jpg、jpeg。
/// 保存后写入 LocalApplicationData\Takt\SerialTxt\Avatars，库中保存相对路径。
/// </remarks>
public static class TaktAvatar
{
    /// <summary>
    /// 本应用在 LocalApplicationData\Takt 下的目录名。
    /// </summary>
    public const string AppFolder = "SerialTxt";

    /// <summary>
    /// 允许的头像扩展名。
    /// </summary>
    public static readonly string[] Extensions = [".svg", ".gif", ".png", ".jpg", ".jpeg"];

    /// <summary>
    /// 头像仓库根目录。
    /// </summary>
    public static string StoreRoot
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Takt",
            AppFolder);

    /// <summary>
    /// 头像文件目录。
    /// </summary>
    public static string StoreDirectory => Path.Combine(StoreRoot, "Avatars");

    /// <summary>
    /// 判断路径扩展名是否为支持的头像类型。
    /// </summary>
    /// <param name="path">
    /// 文件路径。
    /// </param>
    /// <returns>
    /// 扩展名为 svg、gif、png、jpg 或 jpeg 时为 true。
    /// </returns>
    public static bool IsSupported(string? path)
    {
        var ext = Path.GetExtension(path ?? string.Empty);
        return Extensions.Any(x => string.Equals(x, ext, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 解析头像为本地完整路径。
    /// </summary>
    /// <param name="avatar">
    /// 库中相对路径、本地完整路径或空。
    /// </param>
    /// <returns>
    /// 文件存在时返回完整路径；否则为空。
    /// </returns>
    public static string? Resolve(string? avatar)
    {
        var value = (avatar ?? string.Empty).Trim();
        if (value.Length == 0)
            return null;

        if (Path.IsPathRooted(value))
            {
            var rooted = Takt.Models.Security.TaktPathGuard.RequireLocalPath(value);
            return File.Exists(rooted) ? rooted : null;
        }

        var stored = Takt.Models.Security.TaktPathGuard.CombineInside(StoreRoot, value);
        return File.Exists(stored) ? stored : null;
    }

    /// <summary>
    /// 校验头像并把文件复制到仓库。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名，用作保存文件名。
    /// </param>
    /// <param name="avatar">
    /// 空、相对路径或本地完整路径。
    /// </param>
    /// <returns>
    /// 空字符串或 Avatars/{文件名}。
    /// </returns>
    /// <remarks>
    /// 空值清除该用户已保存头像，界面回退默认图标。
    /// </remarks>
    public static string NormalizeAndStore(string userName, string? avatar)
    {
        var value = (avatar ?? string.Empty).Trim();
        var safeName = SafeFileName(userName);
        if (value.Length == 0)
        {
            DeleteStored(safeName);
            return string.Empty;
        }

        if (!IsSupported(value))
            throw new InvalidOperationException("ui.text.avataronlysupportssvggifpngandjpg.message");

        var source = Resolve(value)
            ?? throw new InvalidOperationException("ui.text.avatarfiledoesnotexist.message");
        Directory.CreateDirectory(StoreDirectory);
        var ext = Path.GetExtension(source);
        var dest = Takt.Models.Security.TaktPathGuard.CombineInside(StoreDirectory, Takt.Models.Security.TaktPathGuard.RequireFileName(safeName + ext));
        DeleteStored(safeName, dest);
        if (!string.Equals(Path.GetFullPath(source), Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
            File.Copy(source, dest, overwrite: true);
        return Path.Combine("Avatars", safeName + ext);
    }

    /// <summary>
    /// 删除该用户已保存的头像文件。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    public static void DeleteFiles(string userName)
    {
        var value = (userName ?? string.Empty).Trim();
        if (value.Length == 0)
            return;

        DeleteStored(SafeFileName(value));
    }

    /// <summary>
    /// 生成可作文件名的用户名。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 去掉非法文件名字符后的名称。
    /// </returns>
    private static string SafeFileName(string userName)
    {
        var value = (userName ?? string.Empty).Trim();
        if (value.Length == 0)
            throw new InvalidOperationException("ui.text.usercodeempty.required");

        foreach (var ch in Path.GetInvalidFileNameChars())
            value = value.Replace(ch, '_');
        return value;
    }

    /// <summary>
    /// 删除该用户已保存的头像文件。
    /// </summary>
    /// <param name="safeName">
    /// 安全文件名。
    /// </param>
    /// <param name="keepPath">
    /// 需要保留的目标文件；为空则全部删除。
    /// </param>
    private static void DeleteStored(string safeName, string? keepPath = null)
    {
        if (!Directory.Exists(StoreDirectory))
            return;

        foreach (var ext in Extensions)
        {
            var path = Path.Combine(StoreDirectory, safeName + ext);
            if (keepPath is not null
                && string.Equals(Path.GetFullPath(path), Path.GetFullPath(keepPath), StringComparison.OrdinalIgnoreCase))
                continue;
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
