// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Repositories
// 文件名称：ITaktRepository.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：通用实体仓储接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;

namespace Takt.Models.Repositories;

/// <summary>
/// 通用实体仓储接口。
/// </summary>
/// <typeparam name="TEntity">
/// 实体类型。
/// </typeparam>
/// <remarks>
/// 参照 Takt.Wise 的 ITaktTenantRepository。本应用实体没有 TenantCode，因此不做租户过滤。
/// 查询默认排除已软删除行。
/// </remarks>
public interface ITaktRepository<TEntity> where TEntity : class, new()
{
    /// <summary>
    /// 当前数据库类型。
    /// </summary>
    SqlSugar.DbType DatabaseType { get; }

    /// <summary>
    /// 按当前数据库方言引用表名或列名。
    /// </summary>
    /// <param name="name">
    /// 表名或列名。
    /// </param>
    /// <returns>
    /// 已引用的标识符。
    /// </returns>
    string QuoteIdentifier(string name);

    /// <summary>
    /// 根据条件检查是否存在记录。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 是否存在。
    /// </returns>
    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate);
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
    Task<TEntity?> GetByIdAsync(long id);

    /// <summary>
    /// 根据字符串主键查询实体。
    /// </summary>
    /// <param name="id">
    /// 字符串主键。
    /// </param>
    /// <returns>
    /// 实体对象。
    /// </returns>
    Task<TEntity?> GetByIdAsync(string id);

    /// <summary>
    /// 根据 Guid 主键查询实体。
    /// </summary>
    /// <param name="id">
    /// Guid 主键。
    /// </param>
    /// <returns>
    /// 实体对象。
    /// </returns>
    Task<TEntity?> GetByIdAsync(Guid id);

    /// <summary>
    /// 根据条件查询单个实体。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 实体对象。
    /// </returns>
    Task<TEntity?> FirstAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// 查询所有实体。
    /// </summary>
    /// <returns>
    /// 实体列表。
    /// </returns>
    Task<List<TEntity>> GetAllAsync();

    /// <summary>
    /// 根据条件查询列表。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 实体列表。
    /// </returns>
    Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate);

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
    Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate, bool includeDeleted);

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
    Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, object>> orderBy, bool isDesc = true);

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
    Task<List<TEntity>> GetListForExportAsync(Expression<Func<TEntity, bool>> predicate, int? maxRows = null);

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
    Task<(List<TEntity> Items, int Total)> GetPagedAsync(int pageIndex, int pageSize);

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
    Task<(List<TEntity> Items, int Total)> GetPagedAsync(
        int pageIndex,
        int pageSize,
        Expression<Func<TEntity, bool>> predicate);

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
    /// 每页大小。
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
    Task<(List<TEntity> Items, int Total)> GetPagedAsync(
        Expression<Func<TEntity, bool>> predicate,
        int pageIndex,
        int pageSize,
        Expression<Func<TEntity, object>>? orderBy = null,
        bool isDesc = true);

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
    Task<TEntity> CreateAsync(TEntity entity);

    /// <summary>
    /// 批量创建实体。
    /// </summary>
    /// <param name="entities">
    /// 实体列表。
    /// </param>
    /// <returns>
    /// 创建的实体数量。
    /// </returns>
    Task<int> CreateRangeAsync(List<TEntity> entities);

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
    Task<bool> UpdateAsync(TEntity entity);

    /// <summary>
    /// 批量更新实体。
    /// </summary>
    /// <param name="entities">
    /// 实体列表。
    /// </param>
    /// <returns>
    /// 更新的实体数量。
    /// </returns>
    Task<int> UpdateRangeAsync(List<TEntity> entities);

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
    Task<int> UpdateAsync(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, TEntity>> columns);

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
    Task<bool> DeleteAsync(long id);

    /// <summary>
    /// 删除字符串主键实体。
    /// </summary>
    /// <param name="id">
    /// 字符串主键。
    /// </param>
    /// <returns>
    /// 是否成功。
    /// </returns>
    Task<bool> DeleteAsync(string id);

    /// <summary>
    /// 删除 Guid 主键实体。
    /// </summary>
    /// <param name="id">
    /// Guid 主键。
    /// </param>
    /// <returns>
    /// 是否成功。
    /// </returns>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>
    /// 根据条件软删除。
    /// </summary>
    /// <param name="predicate">
    /// 删除条件。
    /// </param>
    /// <returns>
    /// 删除的实体数量。
    /// </returns>
    Task<int> DeleteAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// 根据条件物理删除。
    /// </summary>
    /// <param name="predicate">
    /// 删除条件。
    /// </param>
    /// <returns>
    /// 删除的实体数量。
    /// </returns>
    Task<int> DeletePhysicallyAsync(Expression<Func<TEntity, bool>> predicate);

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
    Task<bool> ExistsAsync(long id);

    /// <summary>
    /// 统计符合条件的记录数。
    /// </summary>
    /// <param name="predicate">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 符合条件的记录数。
    /// </returns>
    Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null);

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
    Task<TResult> MaxAsync<TResult>(Expression<Func<TEntity, TResult>> fieldSelector, Expression<Func<TEntity, bool>>? predicate = null);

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
    Task<TResult> MinAsync<TResult>(Expression<Func<TEntity, TResult>> fieldSelector, Expression<Func<TEntity, bool>>? predicate = null);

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
    Task<TResult> SumAsync<TResult>(Expression<Func<TEntity, TResult>> fieldSelector, Expression<Func<TEntity, bool>>? predicate = null) where TResult : struct;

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
    Task<TResult> AvgAsync<TResult>(Expression<Func<TEntity, TResult>> fieldSelector, Expression<Func<TEntity, bool>>? predicate = null) where TResult : struct;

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
    Task<TResult> MedianAsync<TResult>(Expression<Func<TEntity, TResult>> fieldSelector, Expression<Func<TEntity, bool>>? predicate = null) where TResult : struct;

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
    Task<int> GetMaxIntAsync(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<TEntity, int>> fieldSelector,
        bool includeSoftDeleted = false);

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
    Task<IReadOnlyList<Dictionary<string, object>>> QueryReadOnlySqlAsync(
        string sql,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default);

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
    /// 用于没有实体映射的外部表。
    /// </remarks>
    Task<System.Data.DataTable> QueryDataTableAsync(string sql, object? parameters = null);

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
    Task<int> ExecuteSqlAsync(string sql, object? parameters = null);

    // ========================================
    // 事务操作
    // ========================================

    /// <summary>
    /// 开启事务。
    /// </summary>
    void BeginTran();

    /// <summary>
    /// 提交事务。
    /// </summary>
    void CommitTran();

    /// <summary>
    /// 回滚事务。
    /// </summary>
    void RollbackTran();
}
