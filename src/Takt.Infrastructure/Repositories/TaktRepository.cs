// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Repositories
// 文件名称：TaktRepository.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：通用实体仓储实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Data;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using Newtonsoft.Json;
using Serilog;
using SqlSugar;
using Takt.Infrastructure.Db;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Ports;
using Takt.Models.Repositories;
using Takt.Models.Security;

namespace Takt.Infrastructure.Repositories;

/// <summary>
/// 通用实体仓储实现。
/// </summary>
/// <typeparam name="TEntity">
/// 实体类型。
/// </typeparam>
/// <remarks>
/// 参照 Takt.Wise 的 TaktTenantRepository。本应用实体没有 TenantCode，因此不做租户过滤。
/// 存在 IsDeleted 或 IsDelete 时，读取默认排除已删除行。
/// </remarks>
public class TaktRepository<TEntity> : ITaktRepository<TEntity> where TEntity : class, new()
{
    private const int DefaultExportMaxRows = 100_000;
    private readonly PropertyInfo? _primaryKey;
    private readonly bool _identity;
    private readonly PropertyInfo? _deleted;
    private readonly PropertyInfo? _createdAt;
    private readonly string[] _fallbackKeys;

    private readonly TaktDbContext _dbContext;
    private readonly ITaktBizEntityValidator? _bizValidator;
    private readonly bool _bizEntity;

    /// <summary>
    /// 构造通用实体仓储。
    /// </summary>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <param name="bizValidator">
    /// Biz 实体写入校验。
    /// </param>
    public TaktRepository(TaktDbContext dbContext, ITaktBizEntityValidator? bizValidator = null)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _bizValidator = bizValidator;
        _bizEntity = TaktBizEntities.Contains(typeof(TEntity));
        var props = typeof(TEntity).GetProperties(BindingFlags.Instance | BindingFlags.Public);
        foreach (var prop in props)
        {
            var column = prop.GetCustomAttribute<SugarColumn>();
            if (column is { IsPrimaryKey: true })
            {
                _primaryKey = prop;
                _identity = column.IsIdentity;
                break;
            }
        }

        _deleted = props.FirstOrDefault(p => p.Name is "IsDeleted" or "IsDelete");
        _createdAt = props.FirstOrDefault(p => p.Name == "CreatedAt");
        _fallbackKeys = typeof(TEntity).Name switch
        {
            "TaktDtassetScannerIn" => ["In002", "In004"],
            "TaktDtassetScannerOut" => ["Outs004", "Outs006"],
            _ => []
        };
    }

    /// <summary>
    /// 数据库客户端。
    /// </summary>
    protected ISqlSugarClient Db => _dbContext.Client;

    /// <summary>
    /// 在后台线程执行数据库操作。
    /// </summary>
    /// <typeparam name="T">
    /// 结果类型。
    /// </typeparam>
    /// <param name="work">
    /// 数据库操作。
    /// </param>
    /// <returns>
    /// 操作结果。
    /// </returns>
    /// <remarks>
    /// 仓储方法会被界面线程同步等待。SqlSugar 查询在同步完成时会回到调用上下文，界面线程等待会卡住首次绘制。
    /// </remarks>
    private static Task<T> RunOffUiAsync<T>(Func<Task<T>> work)
        => Task.Run(work);

    /// <summary>
    /// 当前数据库类型。
    /// </summary>
    public SqlSugar.DbType DatabaseType => Db.CurrentConnectionConfig.DbType;

    /// <summary>
    /// 按当前数据库方言引用表名或列名。
    /// </summary>
    /// <param name="name">
    /// 表名或列名。
    /// </param>
    /// <returns>
    /// 已引用的标识符。
    /// </returns>
    public string QuoteIdentifier(string name)
        => Takt.Models.Common.TaktDbSql.Quote(Db, name);

    // ========================================
    // 基础查询
    // ========================================

    /// <summary>
    /// 根据ID查询实体。
    /// </summary>
    /// <param name="id">
    /// 实体ID。
    /// </param>
    /// <returns>
    /// 实体对象。
    /// </returns>
    public virtual Task<TEntity?> GetByIdAsync(long id)
        => FindByKeyAsync(id);

    /// <summary>
    /// 根据字符串主键查询实体。
    /// </summary>
    /// <param name="id">
    /// 字符串主键。
    /// </param>
    /// <returns>
    /// 实体对象。
    /// </returns>
    public virtual Task<TEntity?> GetByIdAsync(string id)
        => FindByKeyAsync(id);

    /// <summary>
    /// 根据 Guid 主键查询实体。
    /// </summary>
    /// <param name="id">
    /// Guid 主键。
    /// </param>
    /// <returns>
    /// 实体对象。
    /// </returns>
    public virtual Task<TEntity?> GetByIdAsync(Guid id)
        => FindByKeyAsync(id);

    /// <summary>
    /// 根据条件查询单个实体。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 实体对象。
    /// </returns>
    public virtual async Task<TEntity?> FirstAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await RunOffUiAsync(async () =>
        {
            return await ReadQuery().Where(predicate).FirstAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 查询所有实体。
    /// </summary>
    /// <returns>
    /// 实体列表。
    /// </returns>
    public virtual async Task<List<TEntity>> GetAllAsync()
    {
        return await RunOffUiAsync(async () =>
        {
            return await OrderDefault(ReadQuery()).ToListAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 根据条件查询列表。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 实体列表。
    /// </returns>
    public virtual async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await RunOffUiAsync(async () =>
        {
            return await OrderDefault(ReadQuery().Where(predicate)).ToListAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 根据条件查询列表，可包含已删除行。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <param name="includeDeleted">
    /// true=包含已删除行，false=排除已删除行。
    /// </param>
    /// <returns>
    /// 实体列表。
    /// </returns>
    public virtual async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate, bool includeDeleted)
    {
        return await RunOffUiAsync(async () =>
        {
            var query = includeDeleted ? Db.Queryable<TEntity>() : ReadQuery();
            return await OrderDefault(query.Where(predicate)).ToListAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 根据条件查询列表，并指定排序。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <param name="orderBy">
    /// 排序字段。
    /// </param>
    /// <param name="isDesc">
    /// 是否降序。
    /// </param>
    /// <returns>
    /// 实体列表。
    /// </returns>
    public virtual async Task<List<TEntity>> GetListAsync(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<TEntity, object>> orderBy,
        bool isDesc = true)
    {
        return await RunOffUiAsync(async () =>
        {
            var query = ReadQuery().Where(predicate);
            return isDesc
                ? await query.OrderByDescending(orderBy).ToListAsync()
                : await query.OrderBy(orderBy).ToListAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 导出用条件查询，带上限行数。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <param name="maxRows">
    /// 最大行数；为空时使用默认上限。
    /// </param>
    /// <returns>
    /// 实体列表。
    /// </returns>
    public virtual async Task<List<TEntity>> GetListForExportAsync(
        Expression<Func<TEntity, bool>> predicate,
        int? maxRows = null)
    {
        return await RunOffUiAsync(async () =>
        {
            var take = maxRows ?? DefaultExportMaxRows;
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);
            return await OrderDefault(ReadQuery().Where(predicate)).Take(take).ToListAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    // ========================================
    // 分页查询
    // ========================================

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="pageIndex">
    /// 页码，从 1 开始。
    /// </param>
    /// <param name="pageSize">
    /// 每页大小。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public virtual Task<(List<TEntity> Items, int Total)> GetPagedAsync(int pageIndex, int pageSize)
        => GetPagedAsync(x => true, pageIndex, pageSize);

    /// <summary>
    /// 分页查询，带条件。
    /// </summary>
    /// <param name="pageIndex">
    /// 页码，从 1 开始。
    /// </param>
    /// <param name="pageSize">
    /// 每页大小。
    /// </param>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public virtual Task<(List<TEntity> Items, int Total)> GetPagedAsync(
        int pageIndex,
        int pageSize,
        Expression<Func<TEntity, bool>> predicate)
        => GetPagedAsync(predicate, pageIndex, pageSize, null, isDesc: true);

    /// <summary>
    /// 分页查询，带条件和排序。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <param name="pageIndex">
    /// 页码，从 1 开始。
    /// </param>
    /// <param name="pageSize">
    /// 每页大小。小于等于 0 时返回全部匹配行。
    /// </param>
    /// <param name="orderBy">
    /// 排序字段。
    /// </param>
    /// <param name="isDesc">
    /// 是否降序。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public virtual async Task<(List<TEntity> Items, int Total)> GetPagedAsync(
        Expression<Func<TEntity, bool>> predicate,
        int pageIndex,
        int pageSize,
        Expression<Func<TEntity, object>>? orderBy = null,
        bool isDesc = true)
    {
        return await RunOffUiAsync(async () =>
        {
            pageIndex = pageIndex < 1 ? 1 : pageIndex;
            var filterQuery = ReadQuery().Where(predicate);
            var total = await filterQuery.CountAsync().ConfigureAwait(false);
            var pageQuery = orderBy is null
                ? OrderDefault(filterQuery)
                : isDesc ? filterQuery.OrderByDescending(orderBy) : filterQuery.OrderBy(orderBy);
            if (pageSize <= 0)
                return (await pageQuery.ToListAsync().ConfigureAwait(false), total);

            var items = await pageQuery
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync().ConfigureAwait(false);
            return (items, total);
        }).ConfigureAwait(false);
    }

    // ========================================
    // 新增操作
    // ========================================

    /// <summary>
    /// 创建实体。
    /// </summary>
    /// <param name="entity">
    /// 实体对象。
    /// </param>
    /// <returns>
    /// 创建的实体。
    /// </returns>
    public virtual async Task<TEntity> CreateAsync(TEntity entity)
    {
        return await RunOffUiAsync(async () =>
        {
            ArgumentNullException.ThrowIfNull(entity);
            EnsureGuidKey(entity);
            PrepareCreate(entity);
            if (_identity && _primaryKey is not null)
            {
                var id = await Db.Insertable(entity).ExecuteReturnBigIdentityAsync().ConfigureAwait(false);
                var target = Nullable.GetUnderlyingType(_primaryKey.PropertyType) ?? _primaryKey.PropertyType;
                _primaryKey.SetValue(entity, Convert.ChangeType(id, target, CultureInfo.InvariantCulture));
            }
            else
            {
                await Db.Insertable(entity).ExecuteCommandAsync().ConfigureAwait(false);
            }

            await WriteAuditLogAsync("create", entity, 1).ConfigureAwait(false);
            return entity;
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 批量创建实体。
    /// </summary>
    /// <param name="entities">
    /// 实体列表。
    /// </param>
    /// <returns>
    /// 创建的实体数量。
    /// </returns>
    public virtual async Task<int> CreateRangeAsync(List<TEntity> entities)
    {
        return await RunOffUiAsync(async () =>
        {
            ArgumentNullException.ThrowIfNull(entities);
            if (entities.Count == 0)
                return 0;
            foreach (var entity in entities)
            {
                EnsureGuidKey(entity);
                PrepareCreate(entity);
            }

            var count = await Db.Insertable(entities).ExecuteCommandAsync().ConfigureAwait(false);
            await WriteAuditLogAsync("create", entities[0], count).ConfigureAwait(false);
            return count;
        }).ConfigureAwait(false);
    }

    // ========================================
    // 更新操作
    // ========================================

    /// <summary>
    /// 更新实体。
    /// </summary>
    /// <param name="entity">
    /// 实体对象。
    /// </param>
    /// <returns>
    /// 是否成功。
    /// </returns>
    public virtual async Task<bool> UpdateAsync(TEntity entity)
    {
        return await RunOffUiAsync(async () =>
        {
            ArgumentNullException.ThrowIfNull(entity);
            PrepareUpdate(entity);
            bool updated;
            if (_primaryKey is not null)
                updated = await Db.Updateable(entity).ExecuteCommandAsync().ConfigureAwait(false) > 0;
            else
            {
                var where = BuildFallbackWhere(entity);
                await Db.Deleteable<TEntity>().Where(where).ExecuteCommandAsync().ConfigureAwait(false);
                updated = await Db.Insertable(entity).ExecuteCommandAsync().ConfigureAwait(false) > 0;
            }

            if (updated)
                await WriteAuditLogAsync(IsSoftDeleted(entity) ? "delete" : "update", entity, 1).ConfigureAwait(false);
            return updated;
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 批量更新实体。
    /// </summary>
    /// <param name="entities">
    /// 实体列表。
    /// </param>
    /// <returns>
    /// 更新的实体数量。
    /// </returns>
    public virtual async Task<int> UpdateRangeAsync(List<TEntity> entities)
    {
        return await RunOffUiAsync(async () =>
        {
            ArgumentNullException.ThrowIfNull(entities);
            if (entities.Count == 0)
                return 0;
            foreach (var entity in entities)
                PrepareUpdate(entity);
            if (_primaryKey is not null)
            {
                var updated = await Db.Updateable(entities).ExecuteCommandAsync().ConfigureAwait(false);
                if (updated > 0)
                    await WriteAuditLogAsync("update", entities[0], updated).ConfigureAwait(false);
                return updated;
            }

            var count = 0;
            foreach (var entity in entities)
            {
                if (await UpdateAsync(entity).ConfigureAwait(false))
                    count++;
            }

            return count;
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 根据条件更新。
    /// </summary>
    /// <param name="predicate">
    /// 更新条件。
    /// </param>
    /// <param name="columns">
    /// 更新字段。
    /// </param>
    /// <returns>
    /// 更新的实体数量。
    /// </returns>
    public virtual async Task<int> UpdateAsync(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<TEntity, TEntity>> columns)
    {
        return await RunOffUiAsync(async () =>
        {
            if (_bizEntity)
            {
                var bizRows = await Db.Queryable<TEntity>().Where(predicate).ToListAsync().ConfigureAwait(false);
                if (bizRows.Count == 0)
                    return 0;
                var applyBiz = columns.Compile();
                foreach (var row in bizRows)
                    CopyAssignedColumns(applyBiz(row), row, columns);
                return await UpdateRangeAsync(bizRows).ConfigureAwait(false);
            }

            if (typeof(TaktAuditEntityBase).IsAssignableFrom(typeof(TEntity)))
            {
                var rows = await ReadQuery().Where(predicate).ToListAsync().ConfigureAwait(false);
                if (rows.Count == 0)
                    return 0;
                var apply = columns.Compile();
                foreach (var row in rows)
                    CopyAssignedColumns(apply(row), row, columns);
                return await UpdateRangeAsync(rows).ConfigureAwait(false);
            }

            var count = await Db.Updateable<TEntity>()
                .SetColumns(columns)
                .Where(predicate)
                .ExecuteCommandAsync().ConfigureAwait(false);
            if (count > 0)
                await WriteAuditLogAsync("update", null, count).ConfigureAwait(false);
            return count;
        }).ConfigureAwait(false);
    }

    // ========================================
    // 删除操作
    // ========================================

    /// <summary>
    /// 软删除实体。
    /// </summary>
    /// <param name="id">
    /// 实体ID。
    /// </param>
    /// <returns>
    /// 是否成功。
    /// </returns>
    public virtual Task<bool> DeleteAsync(long id)
        => DeleteByKeyAsync(id);

    /// <summary>
    /// 删除字符串主键实体。
    /// </summary>
    /// <param name="id">
    /// 字符串主键。
    /// </param>
    /// <returns>
    /// 是否成功。
    /// </returns>
    public virtual Task<bool> DeleteAsync(string id)
        => DeleteByKeyAsync(id);

    /// <summary>
    /// 删除 Guid 主键实体。
    /// </summary>
    /// <param name="id">
    /// Guid 主键。
    /// </param>
    /// <returns>
    /// 是否成功。
    /// </returns>
    public virtual Task<bool> DeleteAsync(Guid id)
        => DeleteByKeyAsync(id);

    /// <summary>
    /// 根据条件软删除。
    /// </summary>
    /// <param name="predicate">
    /// 删除条件。
    /// </param>
    /// <returns>
    /// 删除的实体数量。
    /// </returns>
    public virtual async Task<int> DeleteAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await RunOffUiAsync(async () =>
        {
            if (_deleted is null)
            {
                var removed = await Db.Deleteable<TEntity>().Where(predicate).ExecuteCommandAsync().ConfigureAwait(false);
                if (removed > 0)
                    await WriteAuditLogAsync("delete", null, removed).ConfigureAwait(false);
                return removed;
            }

            var rows = await ReadQuery().Where(predicate).ToListAsync().ConfigureAwait(false);
            foreach (var row in rows)
                MarkDeleted(row);
            if (rows.Count == 0)
                return 0;
            var count = await Db.Updateable(rows).ExecuteCommandAsync().ConfigureAwait(false);
            if (count > 0)
                await WriteAuditLogAsync("delete", rows[0], count).ConfigureAwait(false);
            return count;
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 根据条件物理删除。
    /// </summary>
    /// <param name="predicate">
    /// 删除条件。
    /// </param>
    /// <returns>
    /// 删除的实体数量。
    /// </returns>
    public virtual async Task<int> DeletePhysicallyAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await RunOffUiAsync(async () =>
        {
            var count = await Db.Deleteable<TEntity>().Where(predicate).ExecuteCommandAsync().ConfigureAwait(false);
            if (count > 0)
                await WriteAuditLogAsync("delete", null, count).ConfigureAwait(false);
            return count;
        }).ConfigureAwait(false);
    }

    // ========================================
    // 存在性检查
    // ========================================

    /// <summary>
    /// 检查实体是否存在。
    /// </summary>
    /// <param name="id">
    /// 实体ID。
    /// </param>
    /// <returns>
    /// 是否存在。
    /// </returns>
    public virtual async Task<bool> ExistsAsync(long id)
    {
        return await RunOffUiAsync(async () =>
        {
            return await FindByKeyAsync(id).ConfigureAwait(false) is not null;
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 根据条件检查是否存在记录。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 是否存在。
    /// </returns>
    public virtual async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await RunOffUiAsync(async () =>
        {
            return await ReadQuery().Where(predicate).AnyAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 统计符合条件的记录数。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 符合条件的记录数。
    /// </returns>
    public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null)
    {
        return await RunOffUiAsync(async () =>
        {
            var query = ReadQuery();
            if (predicate is not null)
                query = query.Where(predicate);
            return await query.CountAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    // ========================================
    // 聚合统计
    // ========================================

    /// <summary>
    /// 取字段最大值。
    /// </summary>
    /// <typeparam name="TResult">
    /// 字段类型。
    /// </typeparam>
    /// <param name="fieldSelector">
    /// 聚合字段。
    /// </param>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 最大值；无记录时为类型默认值。
    /// </returns>
    public virtual Task<TResult> MaxAsync<TResult>(
        Expression<Func<TEntity, TResult>> fieldSelector,
        Expression<Func<TEntity, bool>>? predicate = null)
        => RunOffUiAsync(() => BuildAggregateReadQuery(predicate).MaxAsync(fieldSelector));

    /// <summary>
    /// 取字段最小值。
    /// </summary>
    /// <typeparam name="TResult">
    /// 字段类型。
    /// </typeparam>
    /// <param name="fieldSelector">
    /// 聚合字段。
    /// </param>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 最小值；无记录时为类型默认值。
    /// </returns>
    public virtual Task<TResult> MinAsync<TResult>(
        Expression<Func<TEntity, TResult>> fieldSelector,
        Expression<Func<TEntity, bool>>? predicate = null)
        => RunOffUiAsync(() => BuildAggregateReadQuery(predicate).MinAsync(fieldSelector));

    /// <summary>
    /// 求字段之和。
    /// </summary>
    /// <typeparam name="TResult">
    /// 字段类型。
    /// </typeparam>
    /// <param name="fieldSelector">
    /// 聚合字段。
    /// </param>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 求和结果；无记录时为类型默认值。
    /// </returns>
    public virtual Task<TResult> SumAsync<TResult>(
        Expression<Func<TEntity, TResult>> fieldSelector,
        Expression<Func<TEntity, bool>>? predicate = null) where TResult : struct
        => RunOffUiAsync(() => BuildAggregateReadQuery(predicate).SumAsync(fieldSelector));

    /// <summary>
    /// 求字段平均值。
    /// </summary>
    /// <typeparam name="TResult">
    /// 字段类型。
    /// </typeparam>
    /// <param name="fieldSelector">
    /// 聚合字段。
    /// </param>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 平均值；无记录时为类型默认值。
    /// </returns>
    public virtual Task<TResult> AvgAsync<TResult>(
        Expression<Func<TEntity, TResult>> fieldSelector,
        Expression<Func<TEntity, bool>>? predicate = null) where TResult : struct
        => RunOffUiAsync(() => BuildAggregateReadQuery(predicate).AvgAsync(fieldSelector));

    /// <summary>
    /// 求字段中位数。
    /// </summary>
    /// <typeparam name="TResult">
    /// 字段类型。
    /// </typeparam>
    /// <param name="fieldSelector">
    /// 聚合字段。
    /// </param>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 中位数；无记录时为类型默认值。
    /// </returns>
    public virtual async Task<TResult> MedianAsync<TResult>(
        Expression<Func<TEntity, TResult>> fieldSelector,
        Expression<Func<TEntity, bool>>? predicate = null) where TResult : struct
    {
        return await RunOffUiAsync(async () =>
        {
            var query = BuildAggregateReadQuery(predicate);
            var count = await query.CountAsync().ConfigureAwait(false);
            if (count == 0)
                return default;

            var skip = checked((count - 1) / 2);
            var ordered = query.OrderBy(Expression.Lambda<Func<TEntity, object>>(
                Expression.Convert(fieldSelector.Body, typeof(object)),
                fieldSelector.Parameters));
            if (count % 2 == 1)
                return await ordered.Skip(skip).Take(1).Select(fieldSelector).FirstAsync().ConfigureAwait(false);

            var middle = await ordered.Skip(skip).Take(2).Select(fieldSelector).ToListAsync().ConfigureAwait(false);
            var average = (Convert.ToDecimal(middle[0]) + Convert.ToDecimal(middle[1])) / 2m;
            return (TResult)Convert.ChangeType(average, typeof(TResult), CultureInfo.InvariantCulture);
        }).ConfigureAwait(false);
    }

    // ========================================
    // 序列与只读脚本
    // ========================================

    /// <summary>
    /// 按条件取整型字段最大值。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <param name="fieldSelector">
    /// 整型字段。
    /// </param>
    /// <param name="includeSoftDeleted">
    /// 为 true 时含已软删行。
    /// </param>
    /// <returns>
    /// 最大值；无记录时为 0。
    /// </returns>
    public virtual async Task<int> GetMaxIntAsync(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<TEntity, int>> fieldSelector,
        bool includeSoftDeleted = false)
    {
        return await RunOffUiAsync(async () =>
        {
            if (!includeSoftDeleted)
                return await MaxAsync(fieldSelector, predicate).ConfigureAwait(false);

            var query = Db.Queryable<TEntity>().Where(predicate);
            if (!await query.AnyAsync().ConfigureAwait(false))
                return 0;
            return await query.MaxAsync(fieldSelector).ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 执行只读 SQL 并返回动态行。
    /// </summary>
    /// <param name="sql">
    /// SQL 文本。
    /// </param>
    /// <param name="parameters">
    /// 命名参数。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消令牌。
    /// </param>
    /// <returns>
    /// 结果行列表。
    /// </returns>
    public virtual async Task<IReadOnlyList<Dictionary<string, object>>> QueryReadOnlySqlAsync(
        string sql,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        return await RunOffUiAsync<IReadOnlyList<Dictionary<string, object>>>(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var text = TaktSqlGuard.RequireReadOnly(sql);

            var sugarParameters = parameters is null
                ? Array.Empty<SugarParameter>()
                : parameters.Select(pair => new SugarParameter(pair.Key, pair.Value)).ToArray();
            var table = sugarParameters.Length == 0
                ? await Db.Ado.GetDataTableAsync(text)
                : await Db.Ado.GetDataTableAsync(text, sugarParameters).ConfigureAwait(false);
            if (table is null || table.Rows.Count == 0)
                return Array.Empty<Dictionary<string, object>>();

            var rows = new List<Dictionary<string, object>>(table.Rows.Count);
            foreach (DataRow dataRow in table.Rows)
            {
                var row = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                foreach (DataColumn column in table.Columns)
                {
                    var value = dataRow[column];
                    row[column.ColumnName] = value == DBNull.Value ? null! : value;
                }

                rows.Add(row);
            }

            return rows;
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 执行只读 SQL 并返回数据表。
    /// </summary>
    /// <param name="sql">
    /// SQL 文本。
    /// </param>
    /// <param name="parameters">
    /// 匿名对象参数。
    /// </param>
    /// <returns>
    /// 结果数据表。
    /// </returns>
    /// <remarks>
    /// 用于没有实体映射的外部表。末尾分号会被去掉。
    /// </remarks>
    public virtual async Task<DataTable> QueryDataTableAsync(string sql, object? parameters = null)
    {
        return await RunOffUiAsync(async () =>
        {
            var text = (sql ?? string.Empty).Trim().TrimEnd(';').Trim();
            text = TaktSqlGuard.RequireReadOnly(text);
            Db.Ado.CommandTimeOut = 0;
            var table = parameters is null
                ? await Db.Ado.GetDataTableAsync(text)
                : await Db.Ado.GetDataTableAsync(text, parameters).ConfigureAwait(false);
            return table ?? new DataTable();
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 执行参数化写入 SQL。
    /// </summary>
    /// <param name="sql">
    /// SQL 文本。
    /// </param>
    /// <param name="parameters">
    /// 匿名对象参数。
    /// </param>
    /// <returns>
    /// 受影响行数。
    /// </returns>
    /// <remarks>
    /// 用于没有实体映射的外部表。只允许 INSERT、UPDATE、DELETE。
    /// </remarks>
    public virtual async Task<int> ExecuteSqlAsync(string sql, object? parameters = null)
    {
        return await RunOffUiAsync(async () =>
        {
            var text = (sql ?? string.Empty).Trim();
            if (text.Length == 0)
                throw new InvalidOperationException("写入 SQL 不能为空。");
            if (text.Contains("--", StringComparison.Ordinal) || text.Contains("/*", StringComparison.Ordinal))
                throw new InvalidOperationException("写入 SQL 不允许注释。");
            foreach (var statement in text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var head = statement.TrimStart();
                if (!head.StartsWith("insert", StringComparison.OrdinalIgnoreCase)
                    && !head.StartsWith("update", StringComparison.OrdinalIgnoreCase)
                    && !head.StartsWith("delete", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("写入 SQL 只允许 INSERT、UPDATE、DELETE。");
            }

            Db.Ado.CommandTimeOut = 0;
            var count = parameters is null
                ? await Db.Ado.ExecuteCommandAsync(text)
                : await Db.Ado.ExecuteCommandAsync(text, parameters).ConfigureAwait(false);
            if (count > 0)
                await WriteAuditLogAsync("sql", null, count).ConfigureAwait(false);
            return count;
        }).ConfigureAwait(false);
    }

    // ========================================
    // 事务管理
    // ========================================

    /// <summary>
    /// 开启事务。
    /// </summary>
    public void BeginTran()
    {
        Db.Ado.BeginTran();
    }

    /// <summary>
    /// 提交事务。
    /// </summary>
    public void CommitTran()
    {
        Db.Ado.CommitTran();
    }

    /// <summary>
    /// 回滚事务。
    /// </summary>
    public void RollbackTran()
    {
        Db.Ado.RollbackTran();
    }

    /// <summary>
    /// 构建默认读取查询。
    /// </summary>
    /// <returns>
    /// 排除已软删除行的查询。
    /// </returns>
    private ISugarQueryable<TEntity> ReadQuery()
    {
        var query = Db.Queryable<TEntity>();
        if (_deleted is null)
            return query;
        var parameter = Expression.Parameter(typeof(TEntity), "x");
        var property = Expression.Property(parameter, _deleted);
        var target = Nullable.GetUnderlyingType(_deleted.PropertyType) ?? _deleted.PropertyType;
        Expression zero = Expression.Constant(Convert.ChangeType(0, target, CultureInfo.InvariantCulture), target);
        if (property.Type != target)
            zero = Expression.Convert(zero, property.Type);
        return query.Where(Expression.Lambda<Func<TEntity, bool>>(Expression.Equal(property, zero), parameter));
    }

    /// <summary>
    /// 构建聚合读取查询。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 可聚合的查询。
    /// </returns>
    private ISugarQueryable<TEntity> BuildAggregateReadQuery(Expression<Func<TEntity, bool>>? predicate)
    {
        var query = ReadQuery();
        if (predicate is not null)
            query = query.Where(predicate);
        return query;
    }

    /// <summary>
    /// 默认按 CreatedAt 降序。
    /// </summary>
    /// <param name="query">
    /// 查询。
    /// </param>
    /// <returns>
    /// 排序后的查询。
    /// </returns>
    private ISugarQueryable<TEntity> OrderDefault(ISugarQueryable<TEntity> query)
    {
        if (_createdAt is null)
            return query;
        var parameter = Expression.Parameter(typeof(TEntity), "x");
        var property = Expression.Convert(Expression.Property(parameter, _createdAt), typeof(object));
        return query.OrderByDescending(Expression.Lambda<Func<TEntity, object>>(property, parameter));
    }

    /// <summary>
    /// 按主键查找。
    /// </summary>
    /// <param name="id">
    /// 主键值。
    /// </param>
    /// <returns>
    /// 实体对象。
    /// </returns>
    private async Task<TEntity?> FindByKeyAsync(object id)
    {
        return await RunOffUiAsync(async () =>
        {
            if (_primaryKey is null)
                throw new InvalidOperationException("实体没有映射主键，请使用 FirstAsync。");
            var parameter = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(parameter, _primaryKey);
            var target = Nullable.GetUnderlyingType(_primaryKey.PropertyType) ?? _primaryKey.PropertyType;
            Expression value = Expression.Constant(Convert.ChangeType(id, target, CultureInfo.InvariantCulture), target);
            if (property.Type != target)
                value = Expression.Convert(value, property.Type);
            var predicate = Expression.Lambda<Func<TEntity, bool>>(Expression.Equal(property, value), parameter);
            return await ReadQuery().Where(predicate).FirstAsync().ConfigureAwait(false);
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 按主键删除。
    /// </summary>
    /// <param name="id">
    /// 主键值。
    /// </param>
    /// <returns>
    /// 是否成功。
    /// </returns>
    private async Task<bool> DeleteByKeyAsync(object id)
    {
        return await RunOffUiAsync(async () =>
        {
            var entity = await FindByKeyAsync(id).ConfigureAwait(false);
            if (entity is null)
                return false;
            bool deleted;
            if (_deleted is null)
                deleted = await Db.Deleteable(entity).ExecuteCommandAsync().ConfigureAwait(false) > 0;
            else
            {
                MarkDeleted(entity);
                deleted = await Db.Updateable(entity).ExecuteCommandAsync().ConfigureAwait(false) > 0;
            }

            if (deleted)
                await WriteAuditLogAsync("delete", entity, 1).ConfigureAwait(false);
            return deleted;
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 标记软删除。
    /// </summary>
    /// <param name="entity">
    /// 实体对象。
    /// </param>
    private void MarkDeleted(TEntity entity)
    {
        if (_deleted is null)
            return;
        var target = Nullable.GetUnderlyingType(_deleted.PropertyType) ?? _deleted.PropertyType;
        _deleted.SetValue(entity, Convert.ChangeType(1, target, CultureInfo.InvariantCulture));
        var now = DateTime.Now;
        var actor = TaktActor.Current;
        if (entity is TaktAuditEntityBase audit)
        {
            audit.DeletedAt = now;
            audit.DeletedBy = actor;
            audit.DeletedIpAddr = TaktActor.CurrentIp;
            audit.UpdatedAt = now;
            audit.UpdatedBy = actor;
            audit.UpdatedIpAddr = TaktActor.CurrentIp;
            return;
        }

        var deletedAt = typeof(TEntity).GetProperty("DeletedAt");
        if (deletedAt is { CanWrite: true })
            deletedAt.SetValue(entity, now);
    }

    /// <summary>
    /// 校验 Biz 实体的新增和更新。
    /// </summary>
    /// <param name="entity">
    /// 待写入实体。
    /// </param>
    /// <remarks>
    /// Auth 实体不在这里校验。Biz 表不初始化，写入仍必须通过校验。
    /// </remarks>
    private void EnsureBizValid(TEntity entity)
    {
        if (!_bizEntity)
            return;
        if (_bizValidator is null)
            throw new InvalidOperationException("未配置 Biz 实体校验：" + typeof(TEntity).Name);
        _bizValidator.EnsureValid(entity);
    }

    /// <summary>
    /// 新增前清理输入并写入创建审计。
    /// </summary>
    /// <param name="entity">
    /// 实体对象。
    /// </param>
    private void PrepareCreate(TEntity entity)
    {
        TaktInputGuard.CleanEntity(entity);
        EnsureBizValid(entity);
        if (entity is not TaktAuditEntityBase audit)
            return;
        if (TaktStringHelper.IsNullOrWhiteSpace(audit.CreatedBy))
            audit.CreatedBy = TaktActor.Current;
        if (TaktStringHelper.IsNullOrWhiteSpace(audit.CreatedIpAddr))
            audit.CreatedIpAddr = TaktActor.CurrentIp;
        if (audit.CreatedAt == default)
            audit.CreatedAt = DateTime.Now;
    }

    /// <summary>
    /// 更新前清理输入并写入更新审计。
    /// </summary>
    /// <param name="entity">
    /// 实体对象。
    /// </param>
    private void PrepareUpdate(TEntity entity)
    {
        TaktInputGuard.CleanEntity(entity);
        EnsureBizValid(entity);
        if (entity is not TaktAuditEntityBase audit)
            return;
        audit.UpdatedBy = TaktActor.Current;
        audit.UpdatedIpAddr = TaktActor.CurrentIp;
        audit.UpdatedAt = DateTime.Now;
        if (audit.IsDeleted != 0)
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(audit.DeletedBy))
                audit.DeletedBy = audit.UpdatedBy;
            if (TaktStringHelper.IsNullOrWhiteSpace(audit.DeletedIpAddr))
                audit.DeletedIpAddr = audit.UpdatedIpAddr;
            audit.DeletedAt ??= audit.UpdatedAt;
        }
    }

    /// <summary>
    /// 判断实体是否已软删除。
    /// </summary>
    /// <param name="entity">
    /// 实体对象。
    /// </param>
    /// <returns>
    /// 已软删除时为 true。
    /// </returns>
    private static bool IsSoftDeleted(TEntity entity)
        => entity is TaktAuditEntityBase { IsDeleted: not 0 };

    /// <summary>
    /// 把条件更新表达式中的赋值列复制到原实体。
    /// </summary>
    /// <param name="source">
    /// 赋值结果。
    /// </param>
    /// <param name="target">
    /// 原实体。
    /// </param>
    /// <param name="columns">
    /// 更新字段表达式。
    /// </param>
    private static void CopyAssignedColumns(TEntity source, TEntity target, Expression<Func<TEntity, TEntity>> columns)
    {
        if (columns.Body is not MemberInitExpression init)
            return;
        foreach (var binding in init.Bindings)
        {
            var prop = typeof(TEntity).GetProperty(binding.Member.Name);
            if (prop is { CanRead: true, CanWrite: true })
                prop.SetValue(target, prop.GetValue(source));
        }
    }

    /// <summary>
    /// 自动写入审计日志。
    /// </summary>
    /// <param name="operType">
    /// 操作类型：create、update、delete。
    /// </param>
    /// <param name="entity">
    /// 受影响实体。条件操作为空。
    /// </param>
    /// <param name="count">
    /// 受影响行数。
    /// </param>
    /// <remarks>
    /// 操作日志实体自身不再重复记审计日志。写入失败只记运行日志，不影响业务写入。
    /// </remarks>
    private async Task WriteAuditLogAsync(string operType, TEntity? entity, int count)
    {
        if (typeof(TEntity).Name.EndsWith("OperLog", StringComparison.Ordinal))
            return;
        try
        {
            var key = entity is null || _primaryKey is null
                ? string.Empty
                : Convert.ToString(_primaryKey.GetValue(entity), CultureInfo.InvariantCulture) ?? string.Empty;
            var payload = TaktSecretSanitizer.Mask(JsonConvert.SerializeObject(new
            {
                entity = typeof(TEntity).Name,
                key,
                count
            }));
            var log = new TaktSerialTxtOperLog
            {
                OperType = operType,
                OperMethod = "TaktRepository<" + typeof(TEntity).Name + ">",
                RequestParam = payload,
                JsonResult = "{\"success\":true}",
                ErrorMsg = string.Empty,
                OperStatus = 1,
                ElapsedMs = 0,
                MachineName = Environment.MachineName,
                SystemInfo = Environment.OSVersion.VersionString,
                OsUiCulture = CultureInfo.CurrentUICulture.Name,
                CpuId = string.Empty,
                CreatedBy = TaktActor.Current,
                CreatedIpAddr = TaktActor.CurrentIp,
                CreatedAt = DateTime.Now,
                IsDeleted = 0
            };
            await Db.Insertable(log).ExecuteCommandAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "自动审计日志写入失败 Entity={Entity}", typeof(TEntity).Name);
        }
    }

    /// <summary>
    /// 补齐空的 Guid 主键。
    /// </summary>
    /// <param name="entity">
    /// 实体对象。
    /// </param>
    private void EnsureGuidKey(TEntity entity)
    {
        if (_primaryKey is null || _identity || _primaryKey.PropertyType != typeof(Guid))
            return;
        var current = (Guid)(_primaryKey.GetValue(entity) ?? Guid.Empty);
        if (current == Guid.Empty)
            _primaryKey.SetValue(entity, Guid.NewGuid());
    }

    /// <summary>
    /// 生成无主键实体的定位条件。
    /// </summary>
    /// <param name="entity">
    /// 实体对象。
    /// </param>
    /// <returns>
    /// SqlSugar 条件。
    /// </returns>
    private List<IConditionalModel> BuildFallbackWhere(TEntity entity)
    {
        var conditions = new List<IConditionalModel>();
        foreach (var name in _fallbackKeys)
        {
            var prop = typeof(TEntity).GetProperty(name) ?? throw new InvalidOperationException("定位字段不存在：" + name);
            var column = prop.GetCustomAttribute<SugarColumn>();
            conditions.Add(new ConditionalModel
            {
                FieldName = TaktStringHelper.IsNullOrWhiteSpace(column?.ColumnName) ? prop.Name : column.ColumnName,
                ConditionalType = ConditionalType.Equal,
                FieldValue = Convert.ToString(prop.GetValue(entity), CultureInfo.InvariantCulture)
            });
        }

        if (conditions.Count == 0)
            throw new InvalidOperationException("实体没有可用的定位字段。");
        return conditions;
    }
}
