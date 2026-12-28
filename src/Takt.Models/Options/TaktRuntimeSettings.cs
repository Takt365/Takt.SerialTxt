// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktRuntimeSettings.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：启动时从配置解析出的连接串与 InitDb。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Options;

/// <summary>
/// 启动时从配置解析出的连接串与 InitDb。
/// </summary>
/// <remarks>
/// 由启动流程从 Database 配置写入，供服务与界面读取。
/// </remarks>
public sealed class TaktRuntimeSettings
{
    /// <summary>
    /// 构造运行时设置。
    /// </summary>
    /// <remarks>
    /// ConnectionString 必须在对象初始化时赋值。
    /// </remarks>
    public TaktRuntimeSettings()
    {
    }

    /// <summary>
    /// 当前数据库连接串。
    /// </summary>
    /// <remarks>
    /// 启动时从 ConnectionStrings 读取并解密后的明文连接串。
    /// </remarks>
    public required string ConnectionString { get; init; }

    /// <summary>
    /// 是否初始化数据库。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Database:InitDb。
    /// true 时由 InitDb 创建 Takt_Wpf_SerialTxt、Takt_Wpf_SerialTxt_OperLog、Takt_Wpf_SerialTxt_FileLog。
    /// </remarks>
    public bool InitDb { get; init; }
}
