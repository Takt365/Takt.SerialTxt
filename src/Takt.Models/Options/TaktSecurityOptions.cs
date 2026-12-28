// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktSecurityOptions.cs
// 创建时间：2026-12-26
// 创建人：Takt365(Cursor AI)
// 功能描述：XSS 与注入防护开关配置。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Options;

/// <summary>
/// 安全防护配置。
/// </summary>
/// <remarks>
/// 对应 appsettings.json 节点 <c>Security</c>。
/// 各开关缺省为 true。true=启用对应防护，false=关闭对应防护。
/// </remarks>
public sealed class TaktSecurityOptions
{
    /// <summary>
    /// 配置节名称。
    /// </summary>
    /// <remarks>
    /// 对应 appsettings.json 节点 Security。
    /// </remarks>
    public const string SectionName = "Security";

    /// <summary>
    /// 是否启用 XSS 防护。
    /// </summary>
    /// <remarks>
    /// true=清理脚本、事件属性和脚本协议，false=原文通过。
    /// </remarks>
    public bool XssProtection { get; set; } = true;

    /// <summary>
    /// 是否启用 SQL 注入防护。
    /// </summary>
    /// <remarks>
    /// true=校验标识符、只读脚本和注入片段，false=原文通过。
    /// </remarks>
    public bool SqlInjectionProtection { get; set; } = true;

    /// <summary>
    /// 是否启用配置注入防护。
    /// </summary>
    /// <remarks>
    /// true=校验配置键值并禁止 XML 外部实体，false=按原文读取。
    /// </remarks>
    public bool ConfigInjectionProtection { get; set; } = true;

    /// <summary>
    /// 是否启用命令注入防护。
    /// </summary>
    /// <remarks>
    /// true=拒绝命令替换和命令分隔符，false=原文通过。
    /// </remarks>
    public bool CommandInjectionProtection { get; set; } = true;

    /// <summary>
    /// 是否启用日志注入防护。
    /// </summary>
    /// <remarks>
    /// true=去掉日志中的伪造换行，false=按原文写出。
    /// </remarks>
    public bool LogInjectionProtection { get; set; } = true;

    /// <summary>
    /// 是否启用 XAML 注入防护。
    /// </summary>
    /// <remarks>
    /// true=只允许受信模板标记，false=按原文加载。
    /// </remarks>
    public bool XamlInjectionProtection { get; set; } = true;
}
