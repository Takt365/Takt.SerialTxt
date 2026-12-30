// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Repositories
// 文件名称：ITaktDbContext.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：全局唯一数据上下文契约。服务层只依赖本契约，不依赖 Infrastructure。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================


namespace Takt.Models.Repositories;

/// <summary>
/// 全局唯一数据上下文。
/// </summary>
/// <remarks>
/// 由 Infrastructure 的 TaktDbContext 实现，进程内只有一个实例。调用方不得释放。
/// </remarks>
public interface ITaktDbContext
{
    /// <summary>
    /// 当前连接串。
    /// </summary>
    string ConnectionString { get; }

    /// <summary>
    /// SqlSugar CodeFirst：可选建库，并初始化应用表。
    /// </summary>
    /// <param name="enabled">
    /// 是否执行 InitDb；对应 Database:InitDb。
    /// </param>
    void InitDb(bool enabled);

    /// <summary>
    /// 补齐日志表。
    /// </summary>
    void EnsureLogTables();

    /// <summary>
    /// 按 SeedData 开关写入或更新种子行。
    /// </summary>
    /// <param name="enabled">
    /// 是否写入种子；对应 Database:SeedData。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 按业务键判断：不存在则插入，已存在则按当前种子更新。
    /// </remarks>
    void Seed(bool enabled, string userName);

    /// <summary>
    /// 测试连接。
    /// </summary>
    /// <returns>
    /// 连接可用时为 true。
    /// </returns>
    bool TestConnection();
}