// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Enums
// 文件名称：TaktLogKind.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：系统日志类别。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Enums;

/// <summary>
/// 系统日志类别。
/// </summary>
/// <remarks>
/// 手动删除日志时指定目标日志表。
/// </remarks>
public enum TaktLogKind
{
    /// <summary>
    /// 登录日志。
    /// </summary>
    /// <remarks>
    /// 对应实体 TaktSerialTxtLoginLog。
    /// </remarks>
    Login = 0,

    /// <summary>
    /// 执行日志。
    /// </summary>
    /// <remarks>
    /// 对应实体 TaktSerialTxtRunLog。
    /// </remarks>
    Run = 1,

    /// <summary>
    /// 操作日志。
    /// </summary>
    /// <remarks>
    /// 对应实体 TaktSerialTxtOperLog。
    /// </remarks>
    Oper = 2,

    /// <summary>
    /// 文件日志。
    /// </summary>
    /// <remarks>
    /// 对应实体 TaktSerialTxtFileLog。
    /// </remarks>
    File = 3
}
