// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktBizEntityValidator.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：Biz 实体写入校验端口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Ports;

/// <summary>
/// Biz 实体写入校验。
/// </summary>
/// <remarks>
/// 仓储在新增和更新 Biz 实体前调用。Biz 表不初始化，写入仍需通过校验。
/// </remarks>
public interface ITaktBizEntityValidator
{
    /// <summary>
    /// 校验待写入的 Biz 实体。
    /// </summary>
    /// <param name="entity">
    /// 待写入实体。
    /// </param>
    void EnsureValid(object entity);
}
