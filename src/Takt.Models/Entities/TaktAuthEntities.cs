// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities
// 文件名称：TaktAuthEntities.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描 Auth 目录中的实体。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;
using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// Auth 目录实体扫描。
/// </summary>
/// <remarks>
/// 只收集命名空间 Takt.Models.Entities.Auth 中带 SugarTable 且继承 TaktEntityBase 的实体。
/// </remarks>
public static class TaktAuthEntities
{
    /// <summary>
    /// Auth 目录命名空间。
    /// </summary>
    public const string AuthNamespace = "Takt.Models.Entities.Auth";

    /// <summary>
    /// 扫描得到的 Auth 实体。
    /// </summary>
    public static readonly Type[] Types = Scan();

    /// <summary>
    /// 扫描 Auth 目录中的实体。
    /// </summary>
    /// <returns>
    /// 按类型名排序的实体类型。
    /// </returns>
    private static Type[] Scan()
    {
        return typeof(TaktEntityBase).Assembly
            .GetTypes()
            .Where(type => type.IsClass
                && !type.IsAbstract
                && type.Namespace == AuthNamespace
                && typeof(TaktEntityBase).IsAssignableFrom(type)
                && type.GetCustomAttribute<SugarTable>() is not null)
            .OrderBy(type => type.Name, StringComparer.Ordinal)
            .ToArray();
    }
}
