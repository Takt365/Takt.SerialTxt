// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities
// 文件名称：TaktAuthSeedAttribute.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：标记 Auth 实体的种子写入方法。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Entities;

/// <summary>
/// Auth 实体种子标记。
/// </summary>
/// <remarks>
/// 标在种子写入方法上。初始化时扫描 Auth 目录实体，并调用对应种子方法。
/// </remarks>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
public sealed class TaktAuthSeedAttribute : Attribute
{
    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="entityType">
    /// 种子对应的 Auth 实体。
    /// </param>
    /// <param name="order">
    /// 写入顺序。数值越小越先写入。
    /// </param>
    public TaktAuthSeedAttribute(Type entityType, int order)
    {
        EntityType = entityType ?? throw new ArgumentNullException(nameof(entityType));
        Order = order;
    }

    /// <summary>
    /// 种子对应的 Auth 实体。
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// 写入顺序。
    /// </summary>
    /// <remarks>
    /// 10=权限，20=角色，30=用户，40=角色用户，50=角色菜单，60=语言，70=翻译。
    /// </remarks>
    public int Order { get; }
}
