// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktQueryDicts.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：表格列绑定字段与字典的对照，高级查询据此使用字典选择器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Constants;

/// <summary>
/// 表格字段字典对照。
/// </summary>
/// <remarks>
/// 键为表格列绑定路径。
/// 固定字典：IsBuiltin、IsDefault、IsEnabled、IsGranted 用 <see cref="TaktFlagDict"/>，高级查询单选，新增编辑开关；
/// OperStatusText、ResultText 用 <see cref="TaktResultDict"/>，单选；
/// UserTypeName 用 <see cref="TaktUserRoles.UserTypeNames"/>，MenuTypeName 用 <see cref="TaktMenuTypes.Names"/>，下拉按钮。
/// DateFormat、CurrencyCode、Calendar、Module 分别用日期格式、货币、历法、翻译模块字典，下拉按钮。
/// 只登记取值固定且数量少的代码字典。用户、角色、仕向、运输方式等数据表字段不用选择器，按文本模糊查询。
/// </remarks>
public static class TaktQueryDicts
{
    /// <summary>
    /// 是否类标志字典。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。高级查询用单选，新增、编辑用开关。
    /// </remarks>
    public static readonly TaktQueryDict FlagDict = new(
        [.. TaktFlagDict.Values.Select(value => (value, TaktFlagDict.DisplayName(value)))],
        true);

    /// <summary>
    /// 处理结果字典。
    /// </summary>
    private static readonly TaktQueryDict ResultDict = new(
        [.. TaktResultDict.Names.Select(name => (name, name))],
        true);

    /// <summary>
    /// 日期格式字典。
    /// </summary>
    /// <remarks>
    /// 新增、编辑与高级查询均用下拉按钮。
    /// </remarks>
    public static readonly TaktQueryDict DateFormatDict = new(TaktDateFormatDict.Options, false);

    /// <summary>
    /// 货币字典。
    /// </summary>
    /// <remarks>
    /// 新增、编辑与高级查询均用下拉按钮。
    /// </remarks>
    public static readonly TaktQueryDict CurrencyDict = new(TaktCurrencyDict.Options, false);

    /// <summary>
    /// 历法字典。
    /// </summary>
    /// <remarks>
    /// 新增、编辑与高级查询均用下拉按钮。
    /// </remarks>
    public static readonly TaktQueryDict CalendarDict = new(TaktCalendarDict.Options, false);

    /// <summary>
    /// 翻译模块字典。
    /// </summary>
    /// <remarks>
    /// 新增、编辑与高级查询均用下拉按钮。
    /// </remarks>
    public static readonly TaktQueryDict TransModuleDict = new(TaktTransModuleDict.Options, false);

    /// <summary>
    /// 固定字典。
    /// </summary>
    private static readonly Dictionary<string, TaktQueryDict> Fixed = new(StringComparer.Ordinal)
    {
        ["IsBuiltin"] = FlagDict,
        ["DateFormat"] = DateFormatDict,
        ["CurrencyCode"] = CurrencyDict,
        ["Calendar"] = CalendarDict,
        ["Module"] = TransModuleDict,
        ["IsDefault"] = FlagDict,
        ["IsEnabled"] = FlagDict,
        ["IsGranted"] = FlagDict,
        ["OperStatusText"] = ResultDict,
        ["ResultText"] = ResultDict,
        ["UserTypeName"] = new([.. TaktUserRoles.UserTypeNames.Select(name => (name, name))], false),
        ["MenuTypeName"] = new([.. TaktMenuTypes.Names.Select(name => (name, name))], false)
    };

    /// <summary>
    /// 按绑定路径取字典。
    /// </summary>
    /// <param name="path">
    /// 表格列绑定路径。
    /// </param>
    /// <param name="dict">
    /// 字典；未登记时为空。
    /// </param>
    /// <returns>
    /// 已登记且有字典项时为 true。
    /// </returns>
    public static bool TryGet(string? path, out TaktQueryDict? dict)
    {
        dict = null;
        if (path is null || !Fixed.TryGetValue(path, out var fixedDict))
            return false;

        dict = fixedDict;
        return dict.Options.Count > 0;
    }
}
