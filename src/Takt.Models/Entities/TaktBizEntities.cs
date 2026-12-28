// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities
// 文件名称：TaktBizEntities.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：扫描 Biz 目录中的实体。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;
using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// Biz 目录实体扫描。
/// </summary>
/// <remarks>
/// Biz 实体不初始化表，但新增和更新仍需校验。
/// </remarks>
public static class TaktBizEntities
{
    /// <summary>
    /// Biz 目录命名空间。
    /// </summary>
    public const string BizNamespace = "Takt.Models.Entities.Biz";

    /// <summary>
    /// 扫描得到的 Biz 实体。
    /// </summary>
    public static readonly Type[] Types = Scan();

    /// <summary>
    /// 判断类型是否为 Biz 实体。
    /// </summary>
    /// <param name="type">
    /// 实体类型。
    /// </param>
    /// <returns>
    /// 属于 Biz 目录实体时为 true。
    /// </returns>
    public static bool Contains(Type type)
        => Types.Contains(type);

    /// <summary>
    /// 扫描 Biz 目录中的实体。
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
                && type.Namespace == BizNamespace
                && type.GetCustomAttribute<SugarTable>() is not null)
            .OrderBy(type => type.Name, StringComparer.Ordinal)
            .ToArray();
    }
}
