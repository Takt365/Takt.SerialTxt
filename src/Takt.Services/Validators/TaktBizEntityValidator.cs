// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators
// 文件名称：TaktBizEntityValidator.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：按 Biz 实体查找新增传输对象并执行校验。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.Concurrent;
using Mapster;
using Takt.Models.Entities;
using Takt.Models.Ports;

namespace Takt.Services.Validators;

/// <summary>
/// Biz 实体写入校验。
/// </summary>
/// <remarks>
/// 实体 TaktXxx 对应传输对象 TaktXxxCreateDto。
/// </remarks>
public sealed class TaktBizEntityValidator : ITaktBizEntityValidator
{
    private static readonly ConcurrentDictionary<Type, Type> DtoTypes = new();

    /// <summary>
    /// 校验待写入的 Biz 实体。
    /// </summary>
    /// <param name="entity">
    /// 待写入实体。
    /// </param>
    public void EnsureValid(object entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var entityType = entity.GetType();
        if (!TaktBizEntities.Contains(entityType))
            return;
        var dtoType = DtoTypes.GetOrAdd(entityType, ResolveDtoType);
        var dto = entity.Adapt(entityType, dtoType);
        TaktDtoValidator.EnsureValid(dtoType, dto);
    }

    /// <summary>
    /// 查找 Biz 实体对应的新增传输对象。
    /// </summary>
    /// <param name="entityType">
    /// Biz 实体类型。
    /// </param>
    /// <returns>
    /// 新增传输对象类型。
    /// </returns>
    private static Type ResolveDtoType(Type entityType)
    {
        var name = entityType.Name + "CreateDto";
        var dtoType = entityType.Assembly
            .GetTypes()
            .FirstOrDefault(type => type.Name == name && type.Namespace == "Takt.Models.Dtos.Biz");
        return dtoType ?? throw new InvalidOperationException("ui.text.biz.message" + entityType.Name);
    }
}
