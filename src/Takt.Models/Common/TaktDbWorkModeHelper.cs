// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktDbWorkModeHelper.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：数据库工作模式与 InitDb 互转。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Enums;

namespace Takt.Models.Common;

/// <summary>
/// <see cref="TaktDbWorkMode"/> 与 InitDb 互转。
/// </summary>
public static class TaktDbWorkModeHelper
{
    /// <summary>
    /// 由 InitDb 还原工作模式。
    /// </summary>
    /// <param name="initDb">
    /// 是否 InitDb。
    /// </param>
    /// <returns>
    /// 对应工作模式。
    /// </returns>
    public static TaktDbWorkMode FromOptions(bool initDb)
        => initDb ? TaktDbWorkMode.Init : TaktDbWorkMode.NoInit;

    /// <summary>
    /// 是否执行 InitDb。
    /// </summary>
    /// <param name="mode">
    /// 工作模式。
    /// </param>
    /// <returns>
    /// 是否 InitDb。
    /// </returns>
    public static bool IsInitDb(TaktDbWorkMode mode)
        => mode == TaktDbWorkMode.Init;

    /// <summary>
    /// 状态栏 / 弹窗显示文案。
    /// </summary>
    /// <param name="mode">
    /// 工作模式。
    /// </param>
    /// <returns>
    /// 显示名。
    /// </returns>
    public static string GetDisplayName(TaktDbWorkMode mode)
        => mode == TaktDbWorkMode.Init ? "初始化" : "不初始化";
}
