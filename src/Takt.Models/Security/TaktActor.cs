// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktActor.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：生成审计字段使用的当前用户、系统用户组合名与本机 IP。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Net.NetworkInformation;
using System.Net.Sockets;
using Takt.Models.Helpers;

namespace Takt.Models.Security;

/// <summary>
/// 审计操作人。
/// </summary>
/// <remarks>
/// CreatedBy、UpdatedBy、DeletedBy 写入格式为应用用户:域/系统用户，例如 admin:EDP01/davis.cheng。
/// CreatedIpAddr、UpdatedIpAddr、DeletedIpAddr 写入本机已启用网卡的 IPv4。
/// 尚未登录时只写域/系统用户。
/// </remarks>
public static class TaktActor
{
    /// <summary>
    /// 当前应用用户名。
    /// </summary>
    /// <remarks>
    /// 只保存登录框中的应用用户名，不包含系统用户。
    /// 未登录时为空字符串。
    /// </remarks>
    public static string AppUser { get; private set; } = string.Empty;

    /// <summary>
    /// 当前审计操作人。
    /// </summary>
    /// <remarks>
    /// 已登录时为应用用户:域/系统用户；未登录时为域/系统用户。
    /// </remarks>
    public static string Current => Stamp(AppUser);

    /// <summary>
    /// 当前本机 IPv4 地址。
    /// </summary>
    /// <remarks>
    /// 已启用且非回环网卡的 IPv4，多个地址用逗号加空格拼接。采集失败时为空字符串。
    /// </remarks>
    public static string CurrentIp
    {
        get
        {
            try
            {
                var addresses = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up
                                && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                    .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                    .Select(a => a.Address.ToString())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x, StringComparer.Ordinal)
                    .ToArray();
                return string.Join(", ", addresses);
            }
            catch
            {
                return string.Empty;
            }
        }
    }

    /// <summary>
    /// 记录当前应用用户。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <remarks>
    /// 登录成功后调用。传入空字符串表示尚未登录，审计只写系统用户。
    /// </remarks>
    public static void SetAppUser(string? userName)
        => AppUser = (userName ?? string.Empty).Trim();

    /// <summary>
    /// 当前 Windows 系统用户。
    /// </summary>
    /// <returns>
    /// 域/系统用户；没有域时只返回系统用户。
    /// </returns>
    /// <remarks>
    /// 系统用户段使用斜杠，例如 EDP01/davis.cheng。
    /// </remarks>
    public static string SystemUser()
    {
        var domain = Environment.UserDomainName;
        var user = Environment.UserName;
        return TaktStringHelper.IsNullOrWhiteSpace(domain) ? user : domain + "/" + user;
    }

    /// <summary>
    /// 把应用用户格式化为审计操作人。
    /// </summary>
    /// <param name="appUser">
    /// 应用用户名。为空时使用已记录的当前应用用户。
    /// </param>
    /// <returns>
    /// 应用用户:域/系统用户。没有应用用户时返回域/系统用户。
    /// </returns>
    /// <remarks>
    /// 已带相同系统用户后缀时不再重复拼接。
    /// </remarks>
    public static string Stamp(string? appUser)
    {
        var user = (appUser ?? string.Empty).Trim();
        if (user.Length == 0)
            user = AppUser;
        var system = SystemUser();
        if (user.Length == 0)
            return system;
        var suffix = ":" + system;
        if (user.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            return user;
        return user + suffix;
    }
}
