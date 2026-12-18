// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models
// 文件名称：TaktDbOptions.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：数据库 CodeFirst 开关配置。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Options;

/// <summary>
/// 数据库配置。
/// </summary>
/// <remarks>
/// 对应 appsettings.json 节点 <c>Database</c>（仅 InitDb）。
/// 连接串唯一来源为 <c>ConnectionStrings:Default</c>。
/// 本工具表列名固定为实体属性；设变表列名由 <c>TaktPpSap*</c> 实体特性映射。
/// </remarks>
public sealed class TaktDbOptions
{
    /// <summary>
    /// 配置节名称。
    /// </summary>
    public const string SectionName = "Database";

    /// <summary>
    /// 默认 MSSQL 连接串键名（<c>ConnectionStrings</c> 下）。
    /// </summary>
    public const string DefaultConnectionName = "Default";

    /// <summary>
    /// 是否初始化数据库（建库/建表/补列）。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Database:InitDb。默认 true。
    /// true 时由 <c>TaktDbContext.InitDb</c> 创建 Takt_SerialTxt、Takt_SerialTxt_OperLog、Takt_SerialTxt_FileLog。
    /// </remarks>
    public bool InitDb { get; set; } = true;
}
