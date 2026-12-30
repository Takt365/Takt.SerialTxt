// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktSeedService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：与 InitDb 平级的初始化种子入口。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 初始化种子服务。
/// </summary>
/// <remarks>
/// 配置键 Database:SeedData 与 Database:InitDb 平级。
/// 同一连接串成功写入后再次调用会跳过；进行中的写入会被等待。
/// </remarks>
public interface ITaktSeedService
{
    /// <summary>
    /// 按 Database:SeedData 写入或更新种子。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。为空时 CreatedBy 只写系统用户。
    /// </param>
    /// <remarks>
    /// 按业务键判断：不存在则插入，已存在则按当前种子更新。
    /// </remarks>
    void Apply(string userName);
}
