// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktResultDict.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：处理结果字典：操作状态与扫描结果的成功、失败。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 处理结果字典。
/// </summary>
/// <remarks>
/// 操作日志 OperStatus：1=成功，0=失败，显示为 OperStatusText。
/// 扫描会话 ResultText 同样取成功、失败。
/// </remarks>
public static class TaktResultDict
{
    /// <summary>
    /// 成功的显示名称。
    /// </summary>
    public const string SuccessName = "成功";

    /// <summary>
    /// 失败的显示名称。
    /// </summary>
    public const string FailName = "失败";

    /// <summary>
    /// 字典取值。
    /// </summary>
    /// <remarks>
    /// 顺序：成功、失败。
    /// </remarks>
    public static readonly string[] Names = [SuccessName, FailName];

    /// <summary>
    /// 把处理结果转成显示名称。
    /// </summary>
    /// <param name="success">
    /// true=成功。
    /// </param>
    /// <returns>
    /// 成功或失败。
    /// </returns>
    public static string DisplayName(bool success)
        => success ? SuccessName : FailName;
}
