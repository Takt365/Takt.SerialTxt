// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktMenuTypes.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：菜单类型字典编码与显示名称。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 菜单类型字典。
/// </summary>
/// <remarks>
/// 库内编码：dir=目录，menu=菜单，btn=按钮。
/// 界面与导入使用字典名称。
/// </remarks>
public static class TaktMenuTypes
{
    /// <summary>
    /// 目录类型码。
    /// </summary>
    public const string Directory = "dir";

    /// <summary>
    /// 菜单类型码。
    /// </summary>
    public const string Menu = "menu";

    /// <summary>
    /// 按钮类型码。
    /// </summary>
    public const string Button = "btn";

    /// <summary>
    /// 目录显示名称。
    /// </summary>
    public const string DirectoryName = "目录";

    /// <summary>
    /// 菜单显示名称。
    /// </summary>
    public const string MenuName = "菜单";

    /// <summary>
    /// 按钮显示名称。
    /// </summary>
    public const string ButtonName = "按钮";

    /// <summary>
    /// 菜单类型字典名称。
    /// </summary>
    /// <remarks>
    /// 顺序：目录、菜单、按钮。
    /// </remarks>
    public static readonly string[] Names = [DirectoryName, MenuName, ButtonName];

    /// <summary>
    /// 把菜单类型编码或名称转成字典编码。
    /// </summary>
    /// <param name="menuType">
    /// 菜单类型编码或字典名称。
    /// </param>
    /// <returns>
    /// dir、menu 或 btn。
    /// </returns>
    /// <remarks>
    /// 无法识别时抛出异常。
    /// </remarks>
    public static string Normalize(string? menuType)
    {
        var value = (menuType ?? string.Empty).Trim();
        if (string.Equals(value, Directory, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, DirectoryName, StringComparison.OrdinalIgnoreCase))
            return Directory;
        if (string.Equals(value, Menu, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, MenuName, StringComparison.OrdinalIgnoreCase))
            return Menu;
        if (string.Equals(value, Button, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, ButtonName, StringComparison.OrdinalIgnoreCase))
            return Button;
        throw new InvalidOperationException("菜单类型必须是目录、菜单或按钮。");
    }

    /// <summary>
    /// 把菜单类型编码或名称转成字典名称。
    /// </summary>
    /// <param name="menuType">
    /// 菜单类型编码或字典名称。
    /// </param>
    /// <returns>
    /// 目录、菜单或按钮；无法识别时返回原值。
    /// </returns>
    public static string DisplayName(string? menuType)
    {
        var value = (menuType ?? string.Empty).Trim();
        if (string.Equals(value, Directory, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, DirectoryName, StringComparison.OrdinalIgnoreCase))
            return DirectoryName;
        if (string.Equals(value, Menu, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, MenuName, StringComparison.OrdinalIgnoreCase))
            return MenuName;
        if (string.Equals(value, Button, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, ButtonName, StringComparison.OrdinalIgnoreCase))
            return ButtonName;
        return value;
    }

    /// <summary>
    /// 是否目录或菜单。
    /// </summary>
    /// <param name="menuType">
    /// 菜单类型编码或字典名称。
    /// </param>
    /// <returns>
    /// 目录或菜单时为 true。
    /// </returns>
    public static bool IsContainer(string? menuType)
    {
        var value = DisplayName(menuType);
        return string.Equals(value, DirectoryName, StringComparison.Ordinal)
            || string.Equals(value, MenuName, StringComparison.Ordinal);
    }
}
