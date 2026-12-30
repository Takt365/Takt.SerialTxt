// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktInheritedColumns.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：按实体继承关系向表格补齐主键、基类字段与审计字段列。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections;
using System.Reflection;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Data;
using Takt.Models.Entities;

namespace Takt.Serial.Controls;

/// <summary>
/// 按实体继承关系补齐表格列。
/// </summary>
/// <remarks>
/// 主查询行有 Id 或 Guid 时补主键列。
/// 行类型对应实体继承 <see cref="TaktEntityBase"/> 时显示 Id、ExtField、Remark。
/// 对应实体继承 <see cref="TaktAuditEntityBase"/> 时再显示全部审计字段。
/// 不继承上述基类的外部业务表只保留自身主键，不补审计列。
/// 主键列由列显隐默认隐藏。
/// </remarks>
internal static class TaktInheritedColumns
{
    /// <summary>
    /// 基类字段列。
    /// </summary>
    /// <remarks>
    /// 顺序：Id、ExtField、Remark。主键列单独处理。
    /// </remarks>
    private static readonly (string Path, string Header, double MinWidth)[] EntityFields =
    [
        ("ExtField", "ui.text.extfield.label", 140),
        ("Remark", "ui.text.remark.label", 120)
    ];

    /// <summary>
    /// 审计字段列。
    /// </summary>
    /// <remarks>
    /// 顺序与 <see cref="TaktAuditEntityBase"/> 一致。
    /// </remarks>
    private static readonly (string Path, string Header, double MinWidth)[] AuditFields =
    [
        ("CreatedBy", "ui.text.createdby.label", 120),
        ("CreatedIpAddr", "ui.text.createdipaddr.label", 120),
        ("CreatedAt", "ui.text.createdat.label", 150),
        ("UpdatedBy", "ui.text.updatedby.label", 120),
        ("UpdatedIpAddr", "ui.text.updatedipaddr.label", 120),
        ("UpdatedAt", "ui.text.updatedat.label", 150),
        ("IsDeleted", "ui.text.isdeleted.label", 80),
        ("DeletedBy", "ui.text.deletedby.label", 120),
        ("DeletedIpAddr", "ui.text.deletedipaddr.label", 120),
        ("DeletedAt", "ui.text.deletedat.label", 150)
    ];

    /// <summary>
    /// 实体类型缓存。
    /// </summary>
    private static readonly Dictionary<string, Type> EntityTypes = ScanEntities();

    /// <summary>
    /// 按行类型补齐主键列，并按对应实体继承关系补齐基类列与审计列。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="rowType">
    /// 行类型。
    /// </param>
    /// <remarks>
    /// 行类型为空时不改列。
    /// 已有同绑定路径的列不重复添加。
    /// </remarks>
    public static void Ensure(DataGrid? grid, Type? rowType)
    {
        if (grid is null || rowType is null)
            return;

        var entity = ResolveEntity(rowType);
        var entityBase = entity is not null && typeof(TaktEntityBase).IsAssignableFrom(entity);
        var audit = entity is not null && typeof(TaktAuditEntityBase).IsAssignableFrom(entity);

        RemoveUnexpected(grid, audit);
        EnsurePrimaryKey(grid, rowType);
        if (entityBase)
            EnsureFields(grid, rowType, EntityFields);
        if (audit)
            EnsureFields(grid, rowType, AuditFields);
    }

    /// <summary>
    /// 判断自动生成列是否应按继承关系取消。
    /// </summary>
    /// <param name="rowType">
    /// 行类型。
    /// </param>
    /// <param name="propertyName">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 该列改由本类按主键或继承关系生成时为 true。
    /// </returns>
    public static bool ShouldCancelAutoColumn(Type? rowType, string? propertyName)
    {
        if (rowType is null || string.IsNullOrWhiteSpace(propertyName))
            return false;

        if (string.Equals(propertyName, "Id", StringComparison.Ordinal) && HasProperty(rowType, "Id"))
            return true;
        if (string.Equals(propertyName, "Guid", StringComparison.Ordinal) && HasProperty(rowType, "Guid") && !HasProperty(rowType, "Id"))
            return true;

        var entity = ResolveEntity(rowType);
        if (entity is null)
            return IsAuditPath(propertyName);

        var entityBase = typeof(TaktEntityBase).IsAssignableFrom(entity);
        var audit = typeof(TaktAuditEntityBase).IsAssignableFrom(entity);
        if (IsAuditPath(propertyName))
            return true;
        if (string.Equals(propertyName, "ExtField", StringComparison.Ordinal))
            return true;
        if (string.Equals(propertyName, "Remark", StringComparison.Ordinal))
            return entityBase;
        return false;
    }

    /// <summary>
    /// 从分页源或当前页读取行类型。
    /// </summary>
    /// <param name="pagedSource">
    /// 分页源。
    /// </param>
    /// <param name="pageItems">
    /// 当前页。
    /// </param>
    /// <returns>
    /// 行类型；无法判断时为 null。
    /// </returns>
    public static Type? ReadRowType(object? pagedSource, IEnumerable? pageItems)
    {
        if (pagedSource is not null)
        {
            var type = pagedSource.GetType();
            if (type.IsGenericType)
            {
                var args = type.GetGenericArguments();
                if (args.Length == 1 && args[0] != typeof(object) && args[0] != typeof(string))
                    return args[0];
            }
        }

        if (pageItems is null)
            return null;
        foreach (var item in pageItems)
        {
            if (item is not null)
                return item.GetType();
        }

        return null;
    }

    /// <summary>
    /// 扫描本应用实体类型。
    /// </summary>
    /// <returns>
    /// 类型名到实体类型。
    /// </returns>
    private static Dictionary<string, Type> ScanEntities()
    {
        return typeof(TaktEntityBase).Assembly
            .GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && type.Namespace is not null
                && type.Namespace.StartsWith("Takt.Models.Entities", StringComparison.Ordinal))
            .GroupBy(type => type.Name, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
    }

    /// <summary>
    /// 由行类型解析对应实体。
    /// </summary>
    /// <param name="rowType">
    /// 行类型。
    /// </param>
    /// <returns>
    /// 实体类型；找不到时为 null。
    /// </returns>
    /// <remarks>
    /// 行类型本身是实体时直接返回。
    /// 列表传输对象按类型名去掉 Dto 后匹配实体。
    /// </remarks>
    private static Type? ResolveEntity(Type rowType)
    {
        if (EntityTypes.TryGetValue(rowType.Name, out var self))
            return self;

        var name = rowType.Name;
        if (name.EndsWith("Dto", StringComparison.Ordinal))
            name = name[..^3];
        return EntityTypes.TryGetValue(name, out var entity) ? entity : null;
    }

    /// <summary>
    /// 去掉当前实体继承关系不应出现的审计列。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="audit">
    /// 对应实体是否继承审计基类。
    /// </param>
    /// <remarks>
    /// 外部表的 Remark 是业务字段，不按基类规则删除。
    /// </remarks>
    private static void RemoveUnexpected(DataGrid grid, bool audit)
    {
        if (audit)
            return;

        for (var i = grid.Columns.Count - 1; i >= 0; i--)
        {
            var path = ReadPath(grid.Columns[i]);
            if (IsAuditPath(path))
                grid.Columns.RemoveAt(i);
        }
    }

    /// <summary>
    /// 补齐主键列。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="rowType">
    /// 行类型。
    /// </param>
    /// <remarks>
    /// 优先使用 Id。没有 Id 时使用 Guid。
    /// </remarks>
    private static void EnsurePrimaryKey(DataGrid grid, Type rowType)
    {
        if (HasProperty(rowType, "Id"))
        {
            EnsureColumn(grid, "Id", "ui.text.primarykeyid.label", 70, insertFirst: true);
            return;
        }

        if (HasProperty(rowType, "Guid"))
            EnsureColumn(grid, "Guid", "ui.text.primarykeyguid.label", 220, insertFirst: true);
    }

    /// <summary>
    /// 补齐缺失列。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="rowType">
    /// 行类型。
    /// </param>
    /// <param name="fields">
    /// 字段定义。
    /// </param>
    private static void EnsureFields(
        DataGrid grid,
        Type rowType,
        (string Path, string Header, double MinWidth)[] fields)
    {
        foreach (var field in fields)
        {
            if (!HasProperty(rowType, field.Path))
                continue;
            EnsureColumn(grid, field.Path, field.Header, field.MinWidth, insertFirst: false);
        }
    }

    /// <summary>
    /// 表格没有该绑定时插入列。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="path">
    /// 绑定路径。
    /// </param>
    /// <param name="header">
    /// 列头翻译键。
    /// </param>
    /// <param name="minWidth">
    /// 最小宽度。
    /// </param>
    /// <param name="insertFirst">
    /// 插到内容列最前。
    /// </param>
    private static void EnsureColumn(DataGrid grid, string path, string header, double minWidth, bool insertFirst)
    {
        if (HasPath(grid, path))
            return;

        var column = new DataGridTextColumn
        {
            Header = header,
            Binding = new Binding { Path = new Microsoft.UI.Xaml.PropertyPath(path) },
            Width = new DataGridLength(1, DataGridLengthUnitType.Star),
            MinWidth = minWidth
        };
        TaktDataGridColumnFit.ApplyColumnChrome(column);
        if (insertFirst)
            grid.Columns.Insert(FindContentInsertIndex(grid), column);
        else
            grid.Columns.Insert(FindTrailingInsertIndex(grid), column);
    }

    /// <summary>
    /// 内容列起始插入位置。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 选择列、行号列、展开列之后的索引。
    /// </returns>
    private static int FindContentInsertIndex(DataGrid grid)
    {
        var index = 0;
        foreach (var column in grid.Columns)
        {
            if (column is TaktSelectColumn or TaktRowNumberColumn)
            {
                index++;
                continue;
            }

            if (column is DataGridTemplateColumn && column is not TaktOperationColumn
                && string.IsNullOrWhiteSpace(column.Header?.ToString()))
            {
                index++;
                continue;
            }

            break;
        }

        return index;
    }

    /// <summary>
    /// 操作列之前的插入位置。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 操作列索引；没有操作列时为列数。
    /// </returns>
    private static int FindTrailingInsertIndex(DataGrid grid)
    {
        for (var i = 0; i < grid.Columns.Count; i++)
        {
            if (grid.Columns[i] is TaktOperationColumn)
                return i;
        }

        return grid.Columns.Count;
    }

    /// <summary>
    /// 表格是否已有该绑定路径。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="path">
    /// 绑定路径。
    /// </param>
    /// <returns>
    /// 已有时为 true。
    /// </returns>
    private static bool HasPath(DataGrid grid, string path)
        => grid.Columns.Any(column => string.Equals(ReadPath(column), path, StringComparison.Ordinal));

    /// <summary>
    /// 读取列绑定路径。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 绑定路径；没有绑定则为空。
    /// </returns>
    private static string ReadPath(DataGridColumn column)
    {
        if (column is DataGridBoundColumn bound && bound.Binding is Binding binding)
            return binding.Path?.Path ?? string.Empty;
        return string.Empty;
    }

    /// <summary>
    /// 行类型是否有指定属性。
    /// </summary>
    /// <param name="rowType">
    /// 行类型。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 存在时为 true。
    /// </returns>
    private static bool HasProperty(Type rowType, string name)
        => rowType.GetProperty(name, BindingFlags.Public | BindingFlags.Instance) is not null;

    /// <summary>
    /// 是否为审计字段。
    /// </summary>
    /// <param name="path">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 审计字段时为 true。
    /// </returns>
    private static bool IsAuditPath(string path)
        => AuditFields.Any(field => string.Equals(field.Path, path, StringComparison.Ordinal));
}
