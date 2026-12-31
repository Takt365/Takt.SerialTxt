// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktEntityCatalog.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：实体表、字段与字典四语言种子目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 实体翻译种子目录。
/// </summary>
/// <remarks>
/// 每条依次给出语言代码、翻译键、译文。
/// 同一翻译键按 en-US、ja-JP、zh-CN、zh-HK 连续四行。
/// TransKey 使用 entity.table.*、entity.field.*、entity.user.*、entity.role.*、dict.*、culture.name.*。
/// </remarks>
public static class TaktEntityCatalog
{
    /// <summary>
    /// 实体翻译种子行。
    /// </summary>
    private static readonly TaktEntityText[] Texts =
    [
        new("en-US", "entity.table.takt_wpf_serialtxt_loginlog", "Login log table", "Entity", "TaktSerialTxtLoginLog"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_loginlog", "ログインログテーブル", "Entity", "TaktSerialTxtLoginLog"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_loginlog", "登录日志表", "Entity", "TaktSerialTxtLoginLog"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_loginlog", "登入日誌表", "Entity", "TaktSerialTxtLoginLog"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.usercode", "Login user", "Entity", "TaktSerialTxtLoginLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.usercode", "ログインユーザー", "Entity", "TaktSerialTxtLoginLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.usercode", "登录用户", "Entity", "TaktSerialTxtLoginLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.usercode", "登入用戶", "Entity", "TaktSerialTxtLoginLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.systemuser", "System user", "Entity", "TaktSerialTxtLoginLog.SystemUser"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.systemuser", "システムユーザー", "Entity", "TaktSerialTxtLoginLog.SystemUser"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.systemuser", "系统用户", "Entity", "TaktSerialTxtLoginLog.SystemUser"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.systemuser", "系統用戶", "Entity", "TaktSerialTxtLoginLog.SystemUser"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.logintype", "Login type", "Entity", "TaktSerialTxtLoginLog.LoginType"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.logintype", "ログイン種別", "Entity", "TaktSerialTxtLoginLog.LoginType"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.logintype", "登录类型", "Entity", "TaktSerialTxtLoginLog.LoginType"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.logintype", "登入類型", "Entity", "TaktSerialTxtLoginLog.LoginType"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.loginstatus", "Login result", "Entity", "TaktSerialTxtLoginLog.LoginStatus"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.loginstatus", "ログイン結果", "Entity", "TaktSerialTxtLoginLog.LoginStatus"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.loginstatus", "登录结果", "Entity", "TaktSerialTxtLoginLog.LoginStatus"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.loginstatus", "登入結果", "Entity", "TaktSerialTxtLoginLog.LoginStatus"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.loginmessage", "Login message", "Entity", "TaktSerialTxtLoginLog.LoginMessage"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.loginmessage", "ログインメッセージ", "Entity", "TaktSerialTxtLoginLog.LoginMessage"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.loginmessage", "登录消息", "Entity", "TaktSerialTxtLoginLog.LoginMessage"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.loginmessage", "登入訊息", "Entity", "TaktSerialTxtLoginLog.LoginMessage"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.loginip", "Login IP", "Entity", "TaktSerialTxtLoginLog.LoginIp"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.loginip", "ログインIP", "Entity", "TaktSerialTxtLoginLog.LoginIp"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.loginip", "登录 IP", "Entity", "TaktSerialTxtLoginLog.LoginIp"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.loginip", "登入 IP", "Entity", "TaktSerialTxtLoginLog.LoginIp"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.loginat", "Login time", "Entity", "TaktSerialTxtLoginLog.LoginAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.loginat", "ログイン日時", "Entity", "TaktSerialTxtLoginLog.LoginAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.loginat", "登录时间", "Entity", "TaktSerialTxtLoginLog.LoginAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.loginat", "登入時間", "Entity", "TaktSerialTxtLoginLog.LoginAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.logoutat", "Logout time", "Entity", "TaktSerialTxtLoginLog.LogoutAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.logoutat", "ログアウト日時", "Entity", "TaktSerialTxtLoginLog.LogoutAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.logoutat", "退出时间", "Entity", "TaktSerialTxtLoginLog.LogoutAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.logoutat", "登出時間", "Entity", "TaktSerialTxtLoginLog.LogoutAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.sessionid", "Session ID", "Entity", "TaktSerialTxtLoginLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.sessionid", "セッションID", "Entity", "TaktSerialTxtLoginLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.sessionid", "会话标识", "Entity", "TaktSerialTxtLoginLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.sessionid", "會話標識", "Entity", "TaktSerialTxtLoginLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktSerialTxtLoginLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktSerialTxtLoginLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.elapsedms", "耗时毫秒", "Entity", "TaktSerialTxtLoginLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.elapsedms", "耗時毫秒", "Entity", "TaktSerialTxtLoginLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.hostname", "Host name", "Entity", "TaktSerialTxtLoginLog.HostName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.hostname", "ホスト名", "Entity", "TaktSerialTxtLoginLog.HostName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.hostname", "主机名", "Entity", "TaktSerialTxtLoginLog.HostName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.hostname", "主機名", "Entity", "TaktSerialTxtLoginLog.HostName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.macaddr", "MAC address", "Entity", "TaktSerialTxtLoginLog.MacAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.macaddr", "MACアドレス", "Entity", "TaktSerialTxtLoginLog.MacAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.macaddr", "MAC 地址", "Entity", "TaktSerialTxtLoginLog.MacAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.macaddr", "MAC 地址", "Entity", "TaktSerialTxtLoginLog.MacAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.cpuid", "CPUID", "Entity", "TaktSerialTxtLoginLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.cpuid", "CPUID", "Entity", "TaktSerialTxtLoginLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.cpuid", "CPUID", "Entity", "TaktSerialTxtLoginLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.cpuid", "CPUID", "Entity", "TaktSerialTxtLoginLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.machinename", "Machine name", "Entity", "TaktSerialTxtLoginLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.machinename", "マシン名", "Entity", "TaktSerialTxtLoginLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.machinename", "机器名", "Entity", "TaktSerialTxtLoginLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.machinename", "機器名", "Entity", "TaktSerialTxtLoginLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.systeminfo", "Operating system", "Entity", "TaktSerialTxtLoginLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.systeminfo", "オペレーティングシステム", "Entity", "TaktSerialTxtLoginLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.systeminfo", "操作系统", "Entity", "TaktSerialTxtLoginLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.systeminfo", "作業系統", "Entity", "TaktSerialTxtLoginLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.osuiculture", "System language", "Entity", "TaktSerialTxtLoginLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.osuiculture", "システム言語", "Entity", "TaktSerialTxtLoginLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.osuiculture", "系统语言", "Entity", "TaktSerialTxtLoginLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.osuiculture", "系統語言", "Entity", "TaktSerialTxtLoginLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.framework", "Framework", "Entity", "TaktSerialTxtLoginLog.Framework"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.framework", "フレームワーク", "Entity", "TaktSerialTxtLoginLog.Framework"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.framework", "运行框架", "Entity", "TaktSerialTxtLoginLog.Framework"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.framework", "執行框架", "Entity", "TaktSerialTxtLoginLog.Framework"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.appversion", "App version", "Entity", "TaktSerialTxtLoginLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.appversion", "アプリバージョン", "Entity", "TaktSerialTxtLoginLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.appversion", "程序版本", "Entity", "TaktSerialTxtLoginLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.appversion", "程式版本", "Entity", "TaktSerialTxtLoginLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.id", "Primary key ID", "Entity", "TaktSerialTxtLoginLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.id", "主キーID", "Entity", "TaktSerialTxtLoginLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.id", "主键 Id", "Entity", "TaktSerialTxtLoginLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.id", "主鍵 Id", "Entity", "TaktSerialTxtLoginLog.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.extfield", "Extra field", "Entity", "TaktSerialTxtLoginLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.extfield", "拡張フィールド", "Entity", "TaktSerialTxtLoginLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.extfield", "扩展字段", "Entity", "TaktSerialTxtLoginLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.extfield", "擴展欄位", "Entity", "TaktSerialTxtLoginLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.remark", "Remark", "Entity", "TaktSerialTxtLoginLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.remark", "備考", "Entity", "TaktSerialTxtLoginLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.remark", "备注", "Entity", "TaktSerialTxtLoginLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.remark", "備註", "Entity", "TaktSerialTxtLoginLog.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.createdby", "Creator", "Entity", "TaktSerialTxtLoginLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.createdby", "作成者", "Entity", "TaktSerialTxtLoginLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.createdby", "创建人", "Entity", "TaktSerialTxtLoginLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.createdby", "建立人", "Entity", "TaktSerialTxtLoginLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.createdipaddr", "Created IP", "Entity", "TaktSerialTxtLoginLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.createdipaddr", "作成IP", "Entity", "TaktSerialTxtLoginLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtLoginLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtLoginLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.createdat", "Creation Time", "Entity", "TaktSerialTxtLoginLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.createdat", "作成時間", "Entity", "TaktSerialTxtLoginLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.createdat", "创建时间", "Entity", "TaktSerialTxtLoginLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.createdat", "建立時間", "Entity", "TaktSerialTxtLoginLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.updatedby", "Updater", "Entity", "TaktSerialTxtLoginLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.updatedby", "更新者", "Entity", "TaktSerialTxtLoginLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.updatedby", "更新人", "Entity", "TaktSerialTxtLoginLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.updatedby", "更新人", "Entity", "TaktSerialTxtLoginLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtLoginLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtLoginLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtLoginLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtLoginLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.updatedat", "Update time", "Entity", "TaktSerialTxtLoginLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.updatedat", "更新時間", "Entity", "TaktSerialTxtLoginLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.updatedat", "更新时间", "Entity", "TaktSerialTxtLoginLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.updatedat", "更新時間", "Entity", "TaktSerialTxtLoginLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.isdeleted", "Deleted", "Entity", "TaktSerialTxtLoginLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.isdeleted", "削除済み", "Entity", "TaktSerialTxtLoginLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.isdeleted", "是否删除", "Entity", "TaktSerialTxtLoginLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.isdeleted", "是否刪除", "Entity", "TaktSerialTxtLoginLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.deletedby", "Deleted by", "Entity", "TaktSerialTxtLoginLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.deletedby", "削除者", "Entity", "TaktSerialTxtLoginLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.deletedby", "删除人", "Entity", "TaktSerialTxtLoginLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.deletedby", "刪除人", "Entity", "TaktSerialTxtLoginLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtLoginLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtLoginLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtLoginLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtLoginLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_loginlog.deletedat", "Delete time", "Entity", "TaktSerialTxtLoginLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_loginlog.deletedat", "削除日時", "Entity", "TaktSerialTxtLoginLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_loginlog.deletedat", "删除时间", "Entity", "TaktSerialTxtLoginLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_loginlog.deletedat", "刪除時間", "Entity", "TaktSerialTxtLoginLog.DeletedAt"),

        new("en-US", "entity.table.takt_wpf_serialtxt_runlog", "Run log table", "Entity", "TaktSerialTxtRunLog"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_runlog", "実行ログテーブル", "Entity", "TaktSerialTxtRunLog"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_runlog", "执行日志表", "Entity", "TaktSerialTxtRunLog"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_runlog", "執行日誌表", "Entity", "TaktSerialTxtRunLog"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.loggedat", "Log time", "Entity", "TaktSerialTxtRunLog.LoggedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.loggedat", "ログ日時", "Entity", "TaktSerialTxtRunLog.LoggedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.loggedat", "日志时间", "Entity", "TaktSerialTxtRunLog.LoggedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.loggedat", "日誌時間", "Entity", "TaktSerialTxtRunLog.LoggedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.loglevel", "Log level", "Entity", "TaktSerialTxtRunLog.LogLevel"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.loglevel", "ログレベル", "Entity", "TaktSerialTxtRunLog.LogLevel"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.loglevel", "日志级别", "Entity", "TaktSerialTxtRunLog.LogLevel"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.loglevel", "日誌級別", "Entity", "TaktSerialTxtRunLog.LogLevel"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.logsource", "Log source", "Entity", "TaktSerialTxtRunLog.LogSource"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.logsource", "ログ出力元", "Entity", "TaktSerialTxtRunLog.LogSource"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.logsource", "日志来源", "Entity", "TaktSerialTxtRunLog.LogSource"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.logsource", "日誌來源", "Entity", "TaktSerialTxtRunLog.LogSource"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.logmessage", "Log content", "Entity", "TaktSerialTxtRunLog.LogMessage"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.logmessage", "ログ内容", "Entity", "TaktSerialTxtRunLog.LogMessage"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.logmessage", "日志内容", "Entity", "TaktSerialTxtRunLog.LogMessage"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.logmessage", "日誌內容", "Entity", "TaktSerialTxtRunLog.LogMessage"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.exceptiontext", "Exception", "Entity", "TaktSerialTxtRunLog.ExceptionText"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.exceptiontext", "例外情報", "Entity", "TaktSerialTxtRunLog.ExceptionText"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.exceptiontext", "异常信息", "Entity", "TaktSerialTxtRunLog.ExceptionText"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.exceptiontext", "異常資訊", "Entity", "TaktSerialTxtRunLog.ExceptionText"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.usercode", "Login user", "Entity", "TaktSerialTxtRunLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.usercode", "ログインユーザー", "Entity", "TaktSerialTxtRunLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.usercode", "登录用户", "Entity", "TaktSerialTxtRunLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.usercode", "登入用戶", "Entity", "TaktSerialTxtRunLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.sessionid", "Session ID", "Entity", "TaktSerialTxtRunLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.sessionid", "セッションID", "Entity", "TaktSerialTxtRunLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.sessionid", "会话标识", "Entity", "TaktSerialTxtRunLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.sessionid", "會話標識", "Entity", "TaktSerialTxtRunLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.processid", "Process ID", "Entity", "TaktSerialTxtRunLog.ProcessId"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.processid", "プロセスID", "Entity", "TaktSerialTxtRunLog.ProcessId"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.processid", "进程 ID", "Entity", "TaktSerialTxtRunLog.ProcessId"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.processid", "處理程序 ID", "Entity", "TaktSerialTxtRunLog.ProcessId"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.threadid", "Thread ID", "Entity", "TaktSerialTxtRunLog.ThreadId"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.threadid", "スレッドID", "Entity", "TaktSerialTxtRunLog.ThreadId"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.threadid", "线程 ID", "Entity", "TaktSerialTxtRunLog.ThreadId"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.threadid", "執行緒 ID", "Entity", "TaktSerialTxtRunLog.ThreadId"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.logip", "Local IP", "Entity", "TaktSerialTxtRunLog.LogIp"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.logip", "ローカルIP", "Entity", "TaktSerialTxtRunLog.LogIp"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.logip", "本机 IP", "Entity", "TaktSerialTxtRunLog.LogIp"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.logip", "本機 IP", "Entity", "TaktSerialTxtRunLog.LogIp"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.machinename", "Machine name", "Entity", "TaktSerialTxtRunLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.machinename", "マシン名", "Entity", "TaktSerialTxtRunLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.machinename", "机器名", "Entity", "TaktSerialTxtRunLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.machinename", "機器名", "Entity", "TaktSerialTxtRunLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.appversion", "App version", "Entity", "TaktSerialTxtRunLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.appversion", "アプリバージョン", "Entity", "TaktSerialTxtRunLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.appversion", "程序版本", "Entity", "TaktSerialTxtRunLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.appversion", "程式版本", "Entity", "TaktSerialTxtRunLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.id", "Primary key ID", "Entity", "TaktSerialTxtRunLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.id", "主キーID", "Entity", "TaktSerialTxtRunLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.id", "主键 Id", "Entity", "TaktSerialTxtRunLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.id", "主鍵 Id", "Entity", "TaktSerialTxtRunLog.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.extfield", "Extra field", "Entity", "TaktSerialTxtRunLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.extfield", "拡張フィールド", "Entity", "TaktSerialTxtRunLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.extfield", "扩展字段", "Entity", "TaktSerialTxtRunLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.extfield", "擴展欄位", "Entity", "TaktSerialTxtRunLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.remark", "Remark", "Entity", "TaktSerialTxtRunLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.remark", "備考", "Entity", "TaktSerialTxtRunLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.remark", "备注", "Entity", "TaktSerialTxtRunLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.remark", "備註", "Entity", "TaktSerialTxtRunLog.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.createdby", "Creator", "Entity", "TaktSerialTxtRunLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.createdby", "作成者", "Entity", "TaktSerialTxtRunLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.createdby", "创建人", "Entity", "TaktSerialTxtRunLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.createdby", "建立人", "Entity", "TaktSerialTxtRunLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.createdipaddr", "Created IP", "Entity", "TaktSerialTxtRunLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.createdipaddr", "作成IP", "Entity", "TaktSerialTxtRunLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtRunLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtRunLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.createdat", "Creation Time", "Entity", "TaktSerialTxtRunLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.createdat", "作成時間", "Entity", "TaktSerialTxtRunLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.createdat", "创建时间", "Entity", "TaktSerialTxtRunLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.createdat", "建立時間", "Entity", "TaktSerialTxtRunLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.updatedby", "Updater", "Entity", "TaktSerialTxtRunLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.updatedby", "更新者", "Entity", "TaktSerialTxtRunLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.updatedby", "更新人", "Entity", "TaktSerialTxtRunLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.updatedby", "更新人", "Entity", "TaktSerialTxtRunLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtRunLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtRunLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtRunLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtRunLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.updatedat", "Update time", "Entity", "TaktSerialTxtRunLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.updatedat", "更新時間", "Entity", "TaktSerialTxtRunLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.updatedat", "更新时间", "Entity", "TaktSerialTxtRunLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.updatedat", "更新時間", "Entity", "TaktSerialTxtRunLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.isdeleted", "Deleted", "Entity", "TaktSerialTxtRunLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.isdeleted", "削除済み", "Entity", "TaktSerialTxtRunLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.isdeleted", "是否删除", "Entity", "TaktSerialTxtRunLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.isdeleted", "是否刪除", "Entity", "TaktSerialTxtRunLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.deletedby", "Deleted by", "Entity", "TaktSerialTxtRunLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.deletedby", "削除者", "Entity", "TaktSerialTxtRunLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.deletedby", "删除人", "Entity", "TaktSerialTxtRunLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.deletedby", "刪除人", "Entity", "TaktSerialTxtRunLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtRunLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtRunLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtRunLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtRunLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_runlog.deletedat", "Delete time", "Entity", "TaktSerialTxtRunLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_runlog.deletedat", "削除日時", "Entity", "TaktSerialTxtRunLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_runlog.deletedat", "删除时间", "Entity", "TaktSerialTxtRunLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_runlog.deletedat", "刪除時間", "Entity", "TaktSerialTxtRunLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.opermodule", "Operation module", "Entity", "TaktSerialTxtOperLog.OperModule"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.opermodule", "操作モジュール", "Entity", "TaktSerialTxtOperLog.OperModule"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.opermodule", "操作模块", "Entity", "TaktSerialTxtOperLog.OperModule"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.opermodule", "操作模組", "Entity", "TaktSerialTxtOperLog.OperModule"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.operuser", "Operator", "Entity", "TaktSerialTxtOperLog.OperUser"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.operuser", "操作ユーザー", "Entity", "TaktSerialTxtOperLog.OperUser"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.operuser", "操作用户", "Entity", "TaktSerialTxtOperLog.OperUser"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.operuser", "操作用戶", "Entity", "TaktSerialTxtOperLog.OperUser"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.operip", "Operation IP", "Entity", "TaktSerialTxtOperLog.OperIp"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.operip", "操作IP", "Entity", "TaktSerialTxtOperLog.OperIp"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.operip", "操作 IP", "Entity", "TaktSerialTxtOperLog.OperIp"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.operip", "操作 IP", "Entity", "TaktSerialTxtOperLog.OperIp"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.opertime", "Operation time", "Entity", "TaktSerialTxtOperLog.OperTime"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.opertime", "操作日時", "Entity", "TaktSerialTxtOperLog.OperTime"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.opertime", "操作时间", "Entity", "TaktSerialTxtOperLog.OperTime"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.opertime", "操作時間", "Entity", "TaktSerialTxtOperLog.OperTime"),

        new("en-US", "dict.menutype.dir", "Directory", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.dir", "ディレクトリ", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.dir", "目录", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.dir", "目錄", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.btn", "Button", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.btn", "ボタン", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.btn", "按钮", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.btn", "按鈕", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.menu", "Menu", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.menu", "メニュー", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.menu", "菜单", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.menu", "選單", "Dict", "菜单类型"),

        new("en-US", "dict.usertype.enduser", "End user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.enduser", "エンドユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.enduser", "终端用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.enduser", "終端用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.guest", "Guest user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.guest", "ゲストユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.guest", "来宾用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.guest", "來賓用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.super", "Super user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.super", "スーパーユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.super", "超级用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.super", "超級用戶", "Dict", "用户类型"),

        new("en-US", "entity.field.dtasset_scanner_up.id", "Primary key", "Entity", "TaktDtassetScannerUp.Id"),
        new("ja-JP", "entity.field.dtasset_scanner_up.id", "主キー", "Entity", "TaktDtassetScannerUp.Id"),
        new("zh-CN", "entity.field.dtasset_scanner_up.id", "主键", "Entity", "TaktDtassetScannerUp.Id"),
        new("zh-HK", "entity.field.dtasset_scanner_up.id", "主鍵", "Entity", "TaktDtassetScannerUp.Id"),

        new("en-US", "entity.field.dtasset_scanner_up.outdtime", "Delivery time", "Entity", "TaktDtassetScannerUp.OutDateTime"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outdtime", "出庫時刻", "Entity", "TaktDtassetScannerUp.OutDateTime"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outdtime", "出库时间", "Entity", "TaktDtassetScannerUp.OutDateTime"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outdtime", "出庫時間", "Entity", "TaktDtassetScannerUp.OutDateTime"),

        new("en-US", "entity.field.dtasset_scanner_up.outhip", "Outbound host IP", "Entity", "TaktDtassetScannerUp.OutHostIp"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outhip", "出庫ホスト IP", "Entity", "TaktDtassetScannerUp.OutHostIp"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outhip", "出库主机 IP", "Entity", "TaktDtassetScannerUp.OutHostIp"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outhip", "出庫主機 IP", "Entity", "TaktDtassetScannerUp.OutHostIp"),

        new("en-US", "entity.field.dtasset_scanner_up.outhmac", "Outbound host MAC", "Entity", "TaktDtassetScannerUp.OutHostMac"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outhmac", "出庫ホスト MAC", "Entity", "TaktDtassetScannerUp.OutHostMac"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outhmac", "出库主机 MAC", "Entity", "TaktDtassetScannerUp.OutHostMac"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outhmac", "出庫主機 MAC", "Entity", "TaktDtassetScannerUp.OutHostMac"),

        new("en-US", "entity.field.dtasset_scanner_up.outhname", "Outbound host name", "Entity", "TaktDtassetScannerUp.OutHostName"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outhname", "出庫ホスト名", "Entity", "TaktDtassetScannerUp.OutHostName"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outhname", "出库主机名", "Entity", "TaktDtassetScannerUp.OutHostName"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outhname", "出庫主機名", "Entity", "TaktDtassetScannerUp.OutHostName"),

        new("en-US", "entity.field.dtasset_scanner_up.outs001", "Shipping date", "Entity", "TaktDtassetScannerUp.Outs001"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs001", "出庫日", "Entity", "TaktDtassetScannerUp.Outs001"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs001", "出库日期", "Entity", "TaktDtassetScannerUp.Outs001"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs001", "出庫日期", "Entity", "TaktDtassetScannerUp.Outs001"),

        new("en-US", "entity.field.dtasset_scanner_up.outs002", "Shipping order number", "Entity", "TaktDtassetScannerUp.Outs002"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs002", "出荷伝票番号", "Entity", "TaktDtassetScannerUp.Outs002"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs002", "出货单号", "Entity", "TaktDtassetScannerUp.Outs002"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs002", "出貨單號", "Entity", "TaktDtassetScannerUp.Outs002"),

        new("en-US", "entity.field.dtasset_scanner_up.outs003", "Destination", "Entity", "TaktDtassetScannerUp.Outs003"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs003", "仕向地", "Entity", "TaktDtassetScannerUp.Outs003"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs003", "仕向地", "Entity", "TaktDtassetScannerUp.Outs003"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs003", "仕向地", "Entity", "TaktDtassetScannerUp.Outs003"),

        new("en-US", "entity.field.dtasset_scanner_up.outs004", "Outbound serial number", "Entity", "TaktDtassetScannerUp.Outs004"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs004", "出庫番号", "Entity", "TaktDtassetScannerUp.Outs004"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs004", "出库序号", "Entity", "TaktDtassetScannerUp.Outs004"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs004", "出庫序號", "Entity", "TaktDtassetScannerUp.Outs004"),

        new("en-US", "entity.field.dtasset_scanner_up.outs005", "Product number", "Entity", "TaktDtassetScannerUp.Outs005"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs005", "品番", "Entity", "TaktDtassetScannerUp.Outs005"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs005", "品号", "Entity", "TaktDtassetScannerUp.Outs005"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs005", "品號", "Entity", "TaktDtassetScannerUp.Outs005"),

        new("en-US", "entity.field.dtasset_scanner_up.outs006", "Expanded middle sequence number", "Entity", "TaktDtassetScannerUp.Outs006"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs006", "展開後の中間番号", "Entity", "TaktDtassetScannerUp.Outs006"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs006", "展开后的中间序号", "Entity", "TaktDtassetScannerUp.Outs006"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs006", "展開後的中間序號", "Entity", "TaktDtassetScannerUp.Outs006"),

        new("en-US", "entity.field.dtasset_scanner_up.outs007", "Outbound destination code", "Entity", "TaktDtassetScannerUp.Outs007"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs007", "出庫先コード", "Entity", "TaktDtassetScannerUp.Outs007"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs007", "出库目的地代码", "Entity", "TaktDtassetScannerUp.Outs007"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs007", "出庫目的地代碼", "Entity", "TaktDtassetScannerUp.Outs007"),

        new("en-US", "entity.field.dtasset_scanner_up.outs008", "Outbound quantity", "Entity", "TaktDtassetScannerUp.Outs008"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs008", "出庫数量", "Entity", "TaktDtassetScannerUp.Outs008"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs008", "出库数量", "Entity", "TaktDtassetScannerUp.Outs008"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs008", "出庫數量", "Entity", "TaktDtassetScannerUp.Outs008"),

        new("en-US", "entity.field.dtasset_scanner_up.outsysuid", "Outbound system identification", "Entity", "TaktDtassetScannerUp.OutSysUid"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outsysuid", "出庫システム識別", "Entity", "TaktDtassetScannerUp.OutSysUid"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outsysuid", "出库系统标识", "Entity", "TaktDtassetScannerUp.OutSysUid"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outsysuid", "出庫系統標識", "Entity", "TaktDtassetScannerUp.OutSysUid"),

        new("en-US", "entity.field.dtasset_scanner_up.outuser", "Outbound user", "Entity", "TaktDtassetScannerUp.OutUser"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outuser", "出庫ユーザー", "Entity", "TaktDtassetScannerUp.OutUser"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outuser", "出库用户", "Entity", "TaktDtassetScannerUp.OutUser"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outuser", "出庫用戶", "Entity", "TaktDtassetScannerUp.OutUser"),

        new("en-US", "entity.field.dtasset_scanner_up.studfchar1", "Extended Character 1", "Entity", "TaktDtassetScannerUp.StudfChar1"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfchar1", "拡張文字1", "Entity", "TaktDtassetScannerUp.StudfChar1"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfchar1", "扩展字符1", "Entity", "TaktDtassetScannerUp.StudfChar1"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfchar1", "擴展字元1", "Entity", "TaktDtassetScannerUp.StudfChar1"),

        new("en-US", "entity.field.dtasset_scanner_up.studfchar2", "Extended Character 2", "Entity", "TaktDtassetScannerUp.StudfChar2"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfchar2", "拡張文字2", "Entity", "TaktDtassetScannerUp.StudfChar2"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfchar2", "扩展字符2", "Entity", "TaktDtassetScannerUp.StudfChar2"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfchar2", "擴展字元2", "Entity", "TaktDtassetScannerUp.StudfChar2"),

        new("en-US", "entity.field.dtasset_scanner_up.studfchar3", "Extended Character 3", "Entity", "TaktDtassetScannerUp.StudfChar3"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfchar3", "拡張文字3", "Entity", "TaktDtassetScannerUp.StudfChar3"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfchar3", "扩展字符3", "Entity", "TaktDtassetScannerUp.StudfChar3"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfchar3", "擴展字元3", "Entity", "TaktDtassetScannerUp.StudfChar3"),

        new("en-US", "entity.field.dtasset_scanner_up.studfchar4", "Extended Character 4", "Entity", "TaktDtassetScannerUp.StudfChar4"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfchar4", "拡張文字4", "Entity", "TaktDtassetScannerUp.StudfChar4"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfchar4", "扩展字符4", "Entity", "TaktDtassetScannerUp.StudfChar4"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfchar4", "擴展字元4", "Entity", "TaktDtassetScannerUp.StudfChar4"),

        new("en-US", "entity.field.dtasset_scanner_up.studfint1", "Extended integer 1", "Entity", "TaktDtassetScannerUp.StudfInt1"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfint1", "拡張整数1", "Entity", "TaktDtassetScannerUp.StudfInt1"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfint1", "扩展整数1", "Entity", "TaktDtassetScannerUp.StudfInt1"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfint1", "擴展整數1", "Entity", "TaktDtassetScannerUp.StudfInt1"),

        new("en-US", "entity.field.dtasset_scanner_up.studfint2", "Extended integer 2", "Entity", "TaktDtassetScannerUp.StudfInt2"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfint2", "拡張整数2", "Entity", "TaktDtassetScannerUp.StudfInt2"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfint2", "扩展整数2", "Entity", "TaktDtassetScannerUp.StudfInt2"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfint2", "擴展整數2", "Entity", "TaktDtassetScannerUp.StudfInt2"),

        new("en-US", "entity.field.dtasset_scanner_up.studfint3", "Extended integer 3", "Entity", "TaktDtassetScannerUp.StudfInt3"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfint3", "拡張整数3", "Entity", "TaktDtassetScannerUp.StudfInt3"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfint3", "扩展整数3", "Entity", "TaktDtassetScannerUp.StudfInt3"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfint3", "擴展整數3", "Entity", "TaktDtassetScannerUp.StudfInt3"),

        new("en-US", "entity.field.dtasset_scanner_up.studfint4", "Extended integer 4", "Entity", "TaktDtassetScannerUp.StudfInt4"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfint4", "拡張整数4", "Entity", "TaktDtassetScannerUp.StudfInt4"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfint4", "扩展整数4", "Entity", "TaktDtassetScannerUp.StudfInt4"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfint4", "擴展整數4", "Entity", "TaktDtassetScannerUp.StudfInt4"),

        new("en-US", "entity.field.takt_wpf_serialtxt.deliveryno", "Shipping order number", "Entity", "TaktSerialTxt.DeliveryNo"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.deliveryno", "出荷伝票番号", "Entity", "TaktSerialTxt.DeliveryNo"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.deliveryno", "出货单号", "Entity", "TaktSerialTxt.DeliveryNo"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.deliveryno", "出貨單號", "Entity", "TaktSerialTxt.DeliveryNo"),

        new("en-US", "entity.field.takt_wpf_serialtxt.extfield", "Extra field", "Entity", "TaktSerialTxt.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.extfield", "拡張フィールド", "Entity", "TaktSerialTxt.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.extfield", "扩展字段", "Entity", "TaktSerialTxt.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.extfield", "擴展欄位", "Entity", "TaktSerialTxt.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt.linenumber", "Line #", "Entity", "TaktSerialTxt.LineNumber"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.linenumber", "行番号", "Entity", "TaktSerialTxt.LineNumber"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.linenumber", "行号", "Entity", "TaktSerialTxt.LineNumber"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.linenumber", "行號", "Entity", "TaktSerialTxt.LineNumber"),

        new("en-US", "entity.field.takt_wpf_serialtxt.materialcode", "Material code", "Entity", "TaktSerialTxt.MaterialCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.materialcode", "品目コード", "Entity", "TaktSerialTxt.MaterialCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.materialcode", "物料编码", "Entity", "TaktSerialTxt.MaterialCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.materialcode", "物料編碼", "Entity", "TaktSerialTxt.MaterialCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt.materialdescription", "Material description", "Entity", "TaktSerialTxt.MaterialDescription"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.materialdescription", "品目テキスト", "Entity", "TaktSerialTxt.MaterialDescription"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.materialdescription", "物料描述", "Entity", "TaktSerialTxt.MaterialDescription"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.materialdescription", "物料描述", "Entity", "TaktSerialTxt.MaterialDescription"),

        new("en-US", "entity.field.takt_wpf_serialtxt.outbounddate", "Shipping date", "Entity", "TaktSerialTxt.OutboundDate"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.outbounddate", "出庫日", "Entity", "TaktSerialTxt.OutboundDate"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.outbounddate", "出库日期", "Entity", "TaktSerialTxt.OutboundDate"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.outbounddate", "出庫日期", "Entity", "TaktSerialTxt.OutboundDate"),

        new("en-US", "entity.field.takt_wpf_serialtxt.packingquantity", "Packing quantity", "Entity", "TaktSerialTxt.PackingQuantity"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.packingquantity", "梱包数量", "Entity", "TaktSerialTxt.PackingQuantity"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.packingquantity", "装箱数量", "Entity", "TaktSerialTxt.PackingQuantity"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.packingquantity", "裝箱數量", "Entity", "TaktSerialTxt.PackingQuantity"),

        new("en-US", "entity.field.takt_wpf_serialtxt.remark", "Remark", "Entity", "TaktSerialTxt.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.remark", "備考", "Entity", "TaktSerialTxt.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.remark", "备注", "Entity", "TaktSerialTxt.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.remark", "備註", "Entity", "TaktSerialTxt.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt.serialcode", "Serial Number", "Entity", "TaktSerialTxt.SerialCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.serialcode", "シリアル番号", "Entity", "TaktSerialTxt.SerialCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.serialcode", "序列号", "Entity", "TaktSerialTxt.SerialCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.serialcode", "序列號", "Entity", "TaktSerialTxt.SerialCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt.totalquantity", "Total quantity", "Entity", "TaktSerialTxt.TotalQuantity"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.totalquantity", "合計数量", "Entity", "TaktSerialTxt.TotalQuantity"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.totalquantity", "合计数量", "Entity", "TaktSerialTxt.TotalQuantity"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.totalquantity", "合計數量", "Entity", "TaktSerialTxt.TotalQuantity"),

        new("en-US", "entity.field.takt_wpf_serialtxt.transportmode", "Transportation method", "Entity", "TaktSerialTxt.TransportMode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt.transportmode", "輸送方法", "Entity", "TaktSerialTxt.TransportMode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt.transportmode", "运输方式", "Entity", "TaktSerialTxt.TransportMode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt.transportmode", "運輸方式", "Entity", "TaktSerialTxt.TransportMode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.backupfilename", "Backup file name", "Entity", "TaktSerialTxtFileLog.BackupFileName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.backupfilename", "バックアップファイル名", "Entity", "TaktSerialTxtFileLog.BackupFileName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.backupfilename", "备份文件名", "Entity", "TaktSerialTxtFileLog.BackupFileName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.backupfilename", "備份檔案名", "Entity", "TaktSerialTxtFileLog.BackupFileName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.backuppath", "Backup path", "Entity", "TaktSerialTxtFileLog.BackupPath"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.backuppath", "バックアップパス", "Entity", "TaktSerialTxtFileLog.BackupPath"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.backuppath", "备份路径", "Entity", "TaktSerialTxtFileLog.BackupPath"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.backuppath", "備份路徑", "Entity", "TaktSerialTxtFileLog.BackupPath"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.createdat", "Creation Time", "Entity", "TaktSerialTxtFileLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.createdat", "作成時間", "Entity", "TaktSerialTxtFileLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.createdat", "创建时间", "Entity", "TaktSerialTxtFileLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.createdat", "建立時間", "Entity", "TaktSerialTxtFileLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.createdby", "Creator", "Entity", "TaktSerialTxtFileLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.createdby", "作成者", "Entity", "TaktSerialTxtFileLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.createdby", "创建人", "Entity", "TaktSerialTxtFileLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.createdby", "建立人", "Entity", "TaktSerialTxtFileLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.createdipaddr", "Created IP", "Entity", "TaktSerialTxtFileLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.createdipaddr", "作成IP", "Entity", "TaktSerialTxtFileLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtFileLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtFileLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.deletedat", "Delete time", "Entity", "TaktSerialTxtFileLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.deletedat", "削除日時", "Entity", "TaktSerialTxtFileLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.deletedat", "删除时间", "Entity", "TaktSerialTxtFileLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.deletedat", "刪除時間", "Entity", "TaktSerialTxtFileLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.deletedby", "Deleted by", "Entity", "TaktSerialTxtFileLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.deletedby", "削除者", "Entity", "TaktSerialTxtFileLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.deletedby", "删除人", "Entity", "TaktSerialTxtFileLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.deletedby", "刪除人", "Entity", "TaktSerialTxtFileLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtFileLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtFileLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtFileLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtFileLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.elapsedms", "Elapsed milliseconds", "Entity", "TaktSerialTxtFileLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktSerialTxtFileLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.elapsedms", "耗时毫秒", "Entity", "TaktSerialTxtFileLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.elapsedms", "耗時毫秒", "Entity", "TaktSerialTxtFileLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.extfield", "Extra field", "Entity", "TaktSerialTxtFileLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.extfield", "拡張フィールド", "Entity", "TaktSerialTxtFileLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.extfield", "扩展字段", "Entity", "TaktSerialTxtFileLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.extfield", "擴展欄位", "Entity", "TaktSerialTxtFileLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.id", "Primary key ID", "Entity", "TaktSerialTxtFileLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.id", "主キーID", "Entity", "TaktSerialTxtFileLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.id", "主键 Id", "Entity", "TaktSerialTxtFileLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.id", "主鍵 Id", "Entity", "TaktSerialTxtFileLog.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.inserted", "Number of new rows", "Entity", "TaktSerialTxtFileLog.Inserted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.inserted", "行数を追加", "Entity", "TaktSerialTxtFileLog.Inserted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.inserted", "新增行数", "Entity", "TaktSerialTxtFileLog.Inserted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.inserted", "新增行數", "Entity", "TaktSerialTxtFileLog.Inserted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.isdeleted", "Deleted", "Entity", "TaktSerialTxtFileLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.isdeleted", "削除済み", "Entity", "TaktSerialTxtFileLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.isdeleted", "是否删除", "Entity", "TaktSerialTxtFileLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.isdeleted", "是否刪除", "Entity", "TaktSerialTxtFileLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.message", "Process messages", "Entity", "TaktSerialTxtFileLog.Message"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.message", "プロセスメッセージ", "Entity", "TaktSerialTxtFileLog.Message"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.message", "处理消息", "Entity", "TaktSerialTxtFileLog.Message"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.message", "處理消息", "Entity", "TaktSerialTxtFileLog.Message"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.operstatus", "Operating Status", "Entity", "TaktSerialTxtFileLog.OperStatus"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.operstatus", "操作状態", "Entity", "TaktSerialTxtFileLog.OperStatus"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.operstatus", "操作状态", "Entity", "TaktSerialTxtFileLog.OperStatus"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.operstatus", "操作狀態", "Entity", "TaktSerialTxtFileLog.OperStatus"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.remark", "Remark", "Entity", "TaktSerialTxtFileLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.remark", "備考", "Entity", "TaktSerialTxtFileLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.remark", "备注", "Entity", "TaktSerialTxtFileLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.remark", "備註", "Entity", "TaktSerialTxtFileLog.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.remotefilename", "Remote File Name", "Entity", "TaktSerialTxtFileLog.RemoteFileName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.remotefilename", "リモートファイル名", "Entity", "TaktSerialTxtFileLog.RemoteFileName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.remotefilename", "远程文件名", "Entity", "TaktSerialTxtFileLog.RemoteFileName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.remotefilename", "遠端檔案名", "Entity", "TaktSerialTxtFileLog.RemoteFileName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.rowcount", "Number of lines", "Entity", "TaktSerialTxtFileLog.RowCount"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.rowcount", "行数", "Entity", "TaktSerialTxtFileLog.RowCount"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.rowcount", "行数", "Entity", "TaktSerialTxtFileLog.RowCount"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.rowcount", "行數", "Entity", "TaktSerialTxtFileLog.RowCount"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.targettable", "Target Table", "Entity", "TaktSerialTxtFileLog.TargetTable"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.targettable", "対象テーブル", "Entity", "TaktSerialTxtFileLog.TargetTable"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.targettable", "目标表", "Entity", "TaktSerialTxtFileLog.TargetTable"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.targettable", "目標表", "Entity", "TaktSerialTxtFileLog.TargetTable"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.updated", "Update row count", "Entity", "TaktSerialTxtFileLog.Updated"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.updated", "行数を更新する", "Entity", "TaktSerialTxtFileLog.Updated"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.updated", "更新行数", "Entity", "TaktSerialTxtFileLog.Updated"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.updated", "更新行數", "Entity", "TaktSerialTxtFileLog.Updated"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.updatedat", "Update time", "Entity", "TaktSerialTxtFileLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.updatedat", "更新時間", "Entity", "TaktSerialTxtFileLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.updatedat", "更新时间", "Entity", "TaktSerialTxtFileLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.updatedat", "更新時間", "Entity", "TaktSerialTxtFileLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.updatedby", "Updater", "Entity", "TaktSerialTxtFileLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.updatedby", "更新者", "Entity", "TaktSerialTxtFileLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.updatedby", "更新人", "Entity", "TaktSerialTxtFileLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.updatedby", "更新人", "Entity", "TaktSerialTxtFileLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_filelog.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtFileLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_filelog.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtFileLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_filelog.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtFileLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_filelog.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtFileLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.createdat", "Creation Time", "Entity", "TaktSerialTxtCulture.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.createdat", "作成時間", "Entity", "TaktSerialTxtCulture.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.createdat", "创建时间", "Entity", "TaktSerialTxtCulture.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.createdat", "建立時間", "Entity", "TaktSerialTxtCulture.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.createdby", "Creator", "Entity", "TaktSerialTxtCulture.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.createdby", "作成者", "Entity", "TaktSerialTxtCulture.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.createdby", "创建人", "Entity", "TaktSerialTxtCulture.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.createdby", "建立人", "Entity", "TaktSerialTxtCulture.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.createdipaddr", "Created IP", "Entity", "TaktSerialTxtCulture.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.createdipaddr", "作成IP", "Entity", "TaktSerialTxtCulture.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtCulture.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtCulture.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.deletedat", "Delete time", "Entity", "TaktSerialTxtCulture.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.deletedat", "削除日時", "Entity", "TaktSerialTxtCulture.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.deletedat", "删除时间", "Entity", "TaktSerialTxtCulture.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.deletedat", "刪除時間", "Entity", "TaktSerialTxtCulture.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.deletedby", "Deleted by", "Entity", "TaktSerialTxtCulture.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.deletedby", "削除者", "Entity", "TaktSerialTxtCulture.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.deletedby", "删除人", "Entity", "TaktSerialTxtCulture.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.deletedby", "刪除人", "Entity", "TaktSerialTxtCulture.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtCulture.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtCulture.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtCulture.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtCulture.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.extfield", "Extra field", "Entity", "TaktSerialTxtCulture.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.extfield", "拡張フィールド", "Entity", "TaktSerialTxtCulture.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.extfield", "扩展字段", "Entity", "TaktSerialTxtCulture.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.extfield", "擴展欄位", "Entity", "TaktSerialTxtCulture.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.id", "Primary key ID", "Entity", "TaktSerialTxtCulture.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.id", "主キーID", "Entity", "TaktSerialTxtCulture.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.id", "主键 Id", "Entity", "TaktSerialTxtCulture.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.id", "主鍵 Id", "Entity", "TaktSerialTxtCulture.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.isbuiltin", "Built-in", "Entity", "TaktSerialTxtCulture.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.isbuiltin", "組み込みかどうか", "Entity", "TaktSerialTxtCulture.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.isbuiltin", "是否内置", "Entity", "TaktSerialTxtCulture.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.isbuiltin", "是否內置", "Entity", "TaktSerialTxtCulture.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.isdefault", "Default", "Entity", "TaktSerialTxtCulture.IsDefault"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.isdefault", "既定かどうか", "Entity", "TaktSerialTxtCulture.IsDefault"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.isdefault", "是否默认", "Entity", "TaktSerialTxtCulture.IsDefault"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.isdefault", "是否預設", "Entity", "TaktSerialTxtCulture.IsDefault"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.isdeleted", "Deleted", "Entity", "TaktSerialTxtCulture.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.isdeleted", "削除済み", "Entity", "TaktSerialTxtCulture.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.isdeleted", "是否删除", "Entity", "TaktSerialTxtCulture.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.isdeleted", "是否刪除", "Entity", "TaktSerialTxtCulture.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.isenabled", "Enabled", "Entity", "TaktSerialTxtCulture.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.isenabled", "有効かどうか", "Entity", "TaktSerialTxtCulture.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.isenabled", "是否启用", "Entity", "TaktSerialTxtCulture.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.isenabled", "是否啟用", "Entity", "TaktSerialTxtCulture.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.culturecode", "Culture Code", "Entity", "TaktSerialTxtCulture.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.culturecode", "言語コード", "Entity", "TaktSerialTxtCulture.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.culturecode", "语言代码", "Entity", "TaktSerialTxtCulture.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.culturecode", "語言代碼", "Entity", "TaktSerialTxtCulture.CultureCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.cultureicon", "Culture Icon", "Entity", "TaktSerialTxtCulture.CultureIcon"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.cultureicon", "言語アイコン", "Entity", "TaktSerialTxtCulture.CultureIcon"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.cultureicon", "语言图标", "Entity", "TaktSerialTxtCulture.CultureIcon"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.cultureicon", "語言圖示", "Entity", "TaktSerialTxtCulture.CultureIcon"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.dateformat", "Date format", "Entity", "TaktSerialTxtCulture.DateFormat"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.dateformat", "日付形式", "Entity", "TaktSerialTxtCulture.DateFormat"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.dateformat", "日期格式", "Entity", "TaktSerialTxtCulture.DateFormat"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.dateformat", "日期格式", "Entity", "TaktSerialTxtCulture.DateFormat"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.currencycode", "Currency", "Entity", "TaktSerialTxtCulture.CurrencyCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.currencycode", "通貨", "Entity", "TaktSerialTxtCulture.CurrencyCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.currencycode", "货币", "Entity", "TaktSerialTxtCulture.CurrencyCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.currencycode", "貨幣", "Entity", "TaktSerialTxtCulture.CurrencyCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.calendar", "Calendar", "Entity", "TaktSerialTxtCulture.Calendar"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.calendar", "暦法", "Entity", "TaktSerialTxtCulture.Calendar"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.calendar", "历法", "Entity", "TaktSerialTxtCulture.Calendar"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.calendar", "曆法", "Entity", "TaktSerialTxtCulture.Calendar"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.culturename", "Culture name", "Entity", "TaktSerialTxtCulture.CultureName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.culturename", "言語名", "Entity", "TaktSerialTxtCulture.CultureName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.culturename", "语言名称", "Entity", "TaktSerialTxtCulture.CultureName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.culturename", "語言名稱", "Entity", "TaktSerialTxtCulture.CultureName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.nativename", "Local name", "Entity", "TaktSerialTxtCulture.NativeName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.nativename", "ローカル名", "Entity", "TaktSerialTxtCulture.NativeName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.nativename", "本地名称", "Entity", "TaktSerialTxtCulture.NativeName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.nativename", "本地名稱", "Entity", "TaktSerialTxtCulture.NativeName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.remark", "Remark", "Entity", "TaktSerialTxtCulture.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.remark", "備考", "Entity", "TaktSerialTxtCulture.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.remark", "备注", "Entity", "TaktSerialTxtCulture.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.remark", "備註", "Entity", "TaktSerialTxtCulture.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.sortorder", "Sort order", "Entity", "TaktSerialTxtCulture.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.sortorder", "並び順", "Entity", "TaktSerialTxtCulture.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.sortorder", "排序号", "Entity", "TaktSerialTxtCulture.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.sortorder", "排序號", "Entity", "TaktSerialTxtCulture.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.updatedat", "Update time", "Entity", "TaktSerialTxtCulture.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.updatedat", "更新時間", "Entity", "TaktSerialTxtCulture.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.updatedat", "更新时间", "Entity", "TaktSerialTxtCulture.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.updatedat", "更新時間", "Entity", "TaktSerialTxtCulture.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.updatedby", "Updater", "Entity", "TaktSerialTxtCulture.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.updatedby", "更新者", "Entity", "TaktSerialTxtCulture.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.updatedby", "更新人", "Entity", "TaktSerialTxtCulture.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.updatedby", "更新人", "Entity", "TaktSerialTxtCulture.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_culture.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtCulture.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_culture.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtCulture.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_culture.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtCulture.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_culture.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtCulture.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.cpuid", "CPUID", "Entity", "TaktSerialTxtOperLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.cpuid", "CPUID", "Entity", "TaktSerialTxtOperLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.cpuid", "CPUID", "Entity", "TaktSerialTxtOperLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.cpuid", "CPUID", "Entity", "TaktSerialTxtOperLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.createdat", "Creation Time", "Entity", "TaktSerialTxtOperLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.createdat", "作成時間", "Entity", "TaktSerialTxtOperLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.createdat", "创建时间", "Entity", "TaktSerialTxtOperLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.createdat", "建立時間", "Entity", "TaktSerialTxtOperLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.createdby", "Creator", "Entity", "TaktSerialTxtOperLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.createdby", "作成者", "Entity", "TaktSerialTxtOperLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.createdby", "创建人", "Entity", "TaktSerialTxtOperLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.createdby", "建立人", "Entity", "TaktSerialTxtOperLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.createdipaddr", "Created IP", "Entity", "TaktSerialTxtOperLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.createdipaddr", "作成IP", "Entity", "TaktSerialTxtOperLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtOperLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtOperLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.deletedat", "Delete time", "Entity", "TaktSerialTxtOperLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.deletedat", "削除日時", "Entity", "TaktSerialTxtOperLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.deletedat", "删除时间", "Entity", "TaktSerialTxtOperLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.deletedat", "刪除時間", "Entity", "TaktSerialTxtOperLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.deletedby", "Deleted by", "Entity", "TaktSerialTxtOperLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.deletedby", "削除者", "Entity", "TaktSerialTxtOperLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.deletedby", "删除人", "Entity", "TaktSerialTxtOperLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.deletedby", "刪除人", "Entity", "TaktSerialTxtOperLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtOperLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtOperLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtOperLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtOperLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktSerialTxtOperLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktSerialTxtOperLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.elapsedms", "耗时毫秒", "Entity", "TaktSerialTxtOperLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.elapsedms", "耗時毫秒", "Entity", "TaktSerialTxtOperLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.errormsg", "Error Message", "Entity", "TaktSerialTxtOperLog.ErrorMsg"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.errormsg", "エラーメッセージ", "Entity", "TaktSerialTxtOperLog.ErrorMsg"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.errormsg", "错误消息", "Entity", "TaktSerialTxtOperLog.ErrorMsg"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.errormsg", "錯誤消息", "Entity", "TaktSerialTxtOperLog.ErrorMsg"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.extfield", "Extra field", "Entity", "TaktSerialTxtOperLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.extfield", "拡張フィールド", "Entity", "TaktSerialTxtOperLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.extfield", "扩展字段", "Entity", "TaktSerialTxtOperLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.extfield", "擴展欄位", "Entity", "TaktSerialTxtOperLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.id", "Primary key ID", "Entity", "TaktSerialTxtOperLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.id", "主キーID", "Entity", "TaktSerialTxtOperLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.id", "主键 Id", "Entity", "TaktSerialTxtOperLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.id", "主鍵 Id", "Entity", "TaktSerialTxtOperLog.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.isdeleted", "Deleted", "Entity", "TaktSerialTxtOperLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.isdeleted", "削除済み", "Entity", "TaktSerialTxtOperLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.isdeleted", "是否删除", "Entity", "TaktSerialTxtOperLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.isdeleted", "是否刪除", "Entity", "TaktSerialTxtOperLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.jsonresult", "Return results", "Entity", "TaktSerialTxtOperLog.JsonResult"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.jsonresult", "結果を返す", "Entity", "TaktSerialTxtOperLog.JsonResult"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.jsonresult", "返回结果", "Entity", "TaktSerialTxtOperLog.JsonResult"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.jsonresult", "返回結果", "Entity", "TaktSerialTxtOperLog.JsonResult"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.machinename", "Machine name", "Entity", "TaktSerialTxtOperLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.machinename", "マシン名", "Entity", "TaktSerialTxtOperLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.machinename", "机器名", "Entity", "TaktSerialTxtOperLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.machinename", "機器名", "Entity", "TaktSerialTxtOperLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.opermethod", "How to operate", "Entity", "TaktSerialTxtOperLog.OperMethod"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.opermethod", "操作方法", "Entity", "TaktSerialTxtOperLog.OperMethod"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.opermethod", "操作方法", "Entity", "TaktSerialTxtOperLog.OperMethod"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.opermethod", "操作方法", "Entity", "TaktSerialTxtOperLog.OperMethod"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.operstatus", "Operating Status", "Entity", "TaktSerialTxtOperLog.OperStatus"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.operstatus", "操作状態", "Entity", "TaktSerialTxtOperLog.OperStatus"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.operstatus", "操作状态", "Entity", "TaktSerialTxtOperLog.OperStatus"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.operstatus", "操作狀態", "Entity", "TaktSerialTxtOperLog.OperStatus"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.opertype", "Operation type", "Entity", "TaktSerialTxtOperLog.OperType"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.opertype", "操作タイプ", "Entity", "TaktSerialTxtOperLog.OperType"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.opertype", "操作类型", "Entity", "TaktSerialTxtOperLog.OperType"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.opertype", "操作類型", "Entity", "TaktSerialTxtOperLog.OperType"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.osuiculture", "Culture", "Entity", "TaktSerialTxtOperLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.osuiculture", "言語", "Entity", "TaktSerialTxtOperLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.osuiculture", "语言", "Entity", "TaktSerialTxtOperLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.osuiculture", "語言", "Entity", "TaktSerialTxtOperLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.remark", "Remark", "Entity", "TaktSerialTxtOperLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.remark", "備考", "Entity", "TaktSerialTxtOperLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.remark", "备注", "Entity", "TaktSerialTxtOperLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.remark", "備註", "Entity", "TaktSerialTxtOperLog.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.requestparam", "Request parameters", "Entity", "TaktSerialTxtOperLog.RequestParam"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.requestparam", "リクエストパラメータ", "Entity", "TaktSerialTxtOperLog.RequestParam"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.requestparam", "请求参数", "Entity", "TaktSerialTxtOperLog.RequestParam"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.requestparam", "請求參數", "Entity", "TaktSerialTxtOperLog.RequestParam"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.systeminfo", "System", "Entity", "TaktSerialTxtOperLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.systeminfo", "システム", "Entity", "TaktSerialTxtOperLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.systeminfo", "系统", "Entity", "TaktSerialTxtOperLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.systeminfo", "系統", "Entity", "TaktSerialTxtOperLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.updatedat", "Update time", "Entity", "TaktSerialTxtOperLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.updatedat", "更新時間", "Entity", "TaktSerialTxtOperLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.updatedat", "更新时间", "Entity", "TaktSerialTxtOperLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.updatedat", "更新時間", "Entity", "TaktSerialTxtOperLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.updatedby", "Updater", "Entity", "TaktSerialTxtOperLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.updatedby", "更新者", "Entity", "TaktSerialTxtOperLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.updatedby", "更新人", "Entity", "TaktSerialTxtOperLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.updatedby", "更新人", "Entity", "TaktSerialTxtOperLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_operlog.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtOperLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_operlog.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtOperLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_operlog.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtOperLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_operlog.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtOperLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.createdat", "Creation Time", "Entity", "TaktSerialTxtMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.createdat", "作成時間", "Entity", "TaktSerialTxtMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.createdat", "创建时间", "Entity", "TaktSerialTxtMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.createdat", "建立時間", "Entity", "TaktSerialTxtMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.createdby", "Creator", "Entity", "TaktSerialTxtMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.createdby", "作成者", "Entity", "TaktSerialTxtMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.createdby", "创建人", "Entity", "TaktSerialTxtMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.createdby", "建立人", "Entity", "TaktSerialTxtMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.createdipaddr", "Created IP", "Entity", "TaktSerialTxtMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.createdipaddr", "作成IP", "Entity", "TaktSerialTxtMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.deletedat", "Delete time", "Entity", "TaktSerialTxtMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.deletedat", "削除日時", "Entity", "TaktSerialTxtMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.deletedat", "删除时间", "Entity", "TaktSerialTxtMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.deletedat", "刪除時間", "Entity", "TaktSerialTxtMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.deletedby", "Deleted by", "Entity", "TaktSerialTxtMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.deletedby", "削除者", "Entity", "TaktSerialTxtMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.deletedby", "删除人", "Entity", "TaktSerialTxtMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.deletedby", "刪除人", "Entity", "TaktSerialTxtMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.extfield", "Extra field", "Entity", "TaktSerialTxtMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.extfield", "拡張フィールド", "Entity", "TaktSerialTxtMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.extfield", "扩展字段", "Entity", "TaktSerialTxtMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.extfield", "擴展欄位", "Entity", "TaktSerialTxtMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.id", "Primary key ID", "Entity", "TaktSerialTxtMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.id", "主キーID", "Entity", "TaktSerialTxtMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.id", "主键 Id", "Entity", "TaktSerialTxtMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.id", "主鍵 Id", "Entity", "TaktSerialTxtMenu.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.isdeleted", "Deleted", "Entity", "TaktSerialTxtMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.isdeleted", "削除済み", "Entity", "TaktSerialTxtMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.isdeleted", "是否删除", "Entity", "TaktSerialTxtMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.isdeleted", "是否刪除", "Entity", "TaktSerialTxtMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.isenabled", "Enabled", "Entity", "TaktSerialTxtMenu.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.isenabled", "有効かどうか", "Entity", "TaktSerialTxtMenu.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.isenabled", "是否启用", "Entity", "TaktSerialTxtMenu.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.isenabled", "是否啟用", "Entity", "TaktSerialTxtMenu.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.parentid", "Parent menu Id", "Entity", "TaktSerialTxtMenu.ParentId"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.parentid", "親メニュー Id", "Entity", "TaktSerialTxtMenu.ParentId"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.parentid", "父菜单 Id", "Entity", "TaktSerialTxtMenu.ParentId"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.parentid", "父選單 Id", "Entity", "TaktSerialTxtMenu.ParentId"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.menucode", "Menu code", "Entity", "TaktSerialTxtMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.menucode", "メニューコード", "Entity", "TaktSerialTxtMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.menucode", "菜单编码", "Entity", "TaktSerialTxtMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.menucode", "選單編碼", "Entity", "TaktSerialTxtMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.menuname", "Menu name", "Entity", "TaktSerialTxtMenu.MenuName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.menuname", "メニュー名", "Entity", "TaktSerialTxtMenu.MenuName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.menuname", "菜单名称", "Entity", "TaktSerialTxtMenu.MenuName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.menuname", "選單名稱", "Entity", "TaktSerialTxtMenu.MenuName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.menutype", "Menu type", "Entity", "TaktSerialTxtMenu.MenuType"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.menutype", "メニュータイプ", "Entity", "TaktSerialTxtMenu.MenuType"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.menutype", "菜单类型", "Entity", "TaktSerialTxtMenu.MenuType"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.menutype", "選單類型", "Entity", "TaktSerialTxtMenu.MenuType"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.permission", "Permission code", "Entity", "TaktSerialTxtMenu.Permission"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.permission", "権限コード", "Entity", "TaktSerialTxtMenu.Permission"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.permission", "权限编码", "Entity", "TaktSerialTxtMenu.Permission"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.permission", "權限編碼", "Entity", "TaktSerialTxtMenu.Permission"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.i18nkey", "Translation key", "Entity", "TaktSerialTxtMenu.I18nKey"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.i18nkey", "多言語キー", "Entity", "TaktSerialTxtMenu.I18nKey"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.i18nkey", "多语言键", "Entity", "TaktSerialTxtMenu.I18nKey"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.i18nkey", "多語言鍵", "Entity", "TaktSerialTxtMenu.I18nKey"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.icon", "Icon", "Entity", "TaktSerialTxtMenu.Icon"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.icon", "アイコン", "Entity", "TaktSerialTxtMenu.Icon"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.icon", "图标", "Entity", "TaktSerialTxtMenu.Icon"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.icon", "圖示", "Entity", "TaktSerialTxtMenu.Icon"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.menulevel", "Menu level", "Entity", "TaktSerialTxtMenu.MenuLevel"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.menulevel", "メニュー階層", "Entity", "TaktSerialTxtMenu.MenuLevel"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.menulevel", "菜单层级", "Entity", "TaktSerialTxtMenu.MenuLevel"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.menulevel", "選單層級", "Entity", "TaktSerialTxtMenu.MenuLevel"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.menupath", "Menu path", "Entity", "TaktSerialTxtMenu.MenuPath"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.menupath", "メニューパス", "Entity", "TaktSerialTxtMenu.MenuPath"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.menupath", "菜单路径", "Entity", "TaktSerialTxtMenu.MenuPath"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.menupath", "選單路徑", "Entity", "TaktSerialTxtMenu.MenuPath"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.isleaf", "Is leaf", "Entity", "TaktSerialTxtMenu.IsLeaf"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.isleaf", "葉ノード", "Entity", "TaktSerialTxtMenu.IsLeaf"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.isleaf", "是否叶子", "Entity", "TaktSerialTxtMenu.IsLeaf"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.isleaf", "是否葉子", "Entity", "TaktSerialTxtMenu.IsLeaf"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.routepath", "Route path", "Entity", "TaktSerialTxtMenu.RoutePath"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.routepath", "ルートパス", "Entity", "TaktSerialTxtMenu.RoutePath"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.routepath", "路由路径", "Entity", "TaktSerialTxtMenu.RoutePath"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.routepath", "路由路徑", "Entity", "TaktSerialTxtMenu.RoutePath"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.isvisible", "Visible", "Entity", "TaktSerialTxtMenu.IsVisible"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.isvisible", "表示", "Entity", "TaktSerialTxtMenu.IsVisible"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.isvisible", "是否可见", "Entity", "TaktSerialTxtMenu.IsVisible"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.isvisible", "是否可見", "Entity", "TaktSerialTxtMenu.IsVisible"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.isbuiltin", "Built-in", "Entity", "TaktSerialTxtMenu.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.isbuiltin", "組み込み", "Entity", "TaktSerialTxtMenu.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.isbuiltin", "是否内置", "Entity", "TaktSerialTxtMenu.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.isbuiltin", "是否內置", "Entity", "TaktSerialTxtMenu.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.remark", "Remark", "Entity", "TaktSerialTxtMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.remark", "備考", "Entity", "TaktSerialTxtMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.remark", "备注", "Entity", "TaktSerialTxtMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.remark", "備註", "Entity", "TaktSerialTxtMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.sortorder", "Sort order", "Entity", "TaktSerialTxtMenu.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.sortorder", "並び順", "Entity", "TaktSerialTxtMenu.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.sortorder", "排序号", "Entity", "TaktSerialTxtMenu.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.sortorder", "排序號", "Entity", "TaktSerialTxtMenu.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.updatedat", "Update time", "Entity", "TaktSerialTxtMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.updatedat", "更新時間", "Entity", "TaktSerialTxtMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.updatedat", "更新时间", "Entity", "TaktSerialTxtMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.updatedat", "更新時間", "Entity", "TaktSerialTxtMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.updatedby", "Updater", "Entity", "TaktSerialTxtMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.updatedby", "更新者", "Entity", "TaktSerialTxtMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.updatedby", "更新人", "Entity", "TaktSerialTxtMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.updatedby", "更新人", "Entity", "TaktSerialTxtMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_menu.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_menu.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_menu.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_menu.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.createdat", "Creation Time", "Entity", "TaktSerialTxtRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.createdat", "作成時間", "Entity", "TaktSerialTxtRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.createdat", "创建时间", "Entity", "TaktSerialTxtRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.createdat", "建立時間", "Entity", "TaktSerialTxtRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.createdby", "Creator", "Entity", "TaktSerialTxtRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.createdby", "作成者", "Entity", "TaktSerialTxtRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.createdby", "创建人", "Entity", "TaktSerialTxtRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.createdby", "建立人", "Entity", "TaktSerialTxtRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.createdipaddr", "Created IP", "Entity", "TaktSerialTxtRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.createdipaddr", "作成IP", "Entity", "TaktSerialTxtRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.deletedat", "Delete time", "Entity", "TaktSerialTxtRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.deletedat", "削除日時", "Entity", "TaktSerialTxtRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.deletedat", "删除时间", "Entity", "TaktSerialTxtRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.deletedat", "刪除時間", "Entity", "TaktSerialTxtRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.deletedby", "Deleted by", "Entity", "TaktSerialTxtRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.deletedby", "削除者", "Entity", "TaktSerialTxtRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.deletedby", "删除人", "Entity", "TaktSerialTxtRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.deletedby", "刪除人", "Entity", "TaktSerialTxtRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.extfield", "Extra field", "Entity", "TaktSerialTxtRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.extfield", "拡張フィールド", "Entity", "TaktSerialTxtRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.extfield", "扩展字段", "Entity", "TaktSerialTxtRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.extfield", "擴展欄位", "Entity", "TaktSerialTxtRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.id", "Primary key ID", "Entity", "TaktSerialTxtRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.id", "主キーID", "Entity", "TaktSerialTxtRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.id", "主键 Id", "Entity", "TaktSerialTxtRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.id", "主鍵 Id", "Entity", "TaktSerialTxtRole.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.isbuiltin", "Built-in", "Entity", "TaktSerialTxtRole.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.isbuiltin", "組み込みかどうか", "Entity", "TaktSerialTxtRole.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.isbuiltin", "是否内置", "Entity", "TaktSerialTxtRole.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.isbuiltin", "是否內置", "Entity", "TaktSerialTxtRole.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.isdeleted", "Deleted", "Entity", "TaktSerialTxtRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.isdeleted", "削除済み", "Entity", "TaktSerialTxtRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.isdeleted", "是否删除", "Entity", "TaktSerialTxtRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.isdeleted", "是否刪除", "Entity", "TaktSerialTxtRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.isenabled", "Enabled", "Entity", "TaktSerialTxtRole.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.isenabled", "有効かどうか", "Entity", "TaktSerialTxtRole.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.isenabled", "是否启用", "Entity", "TaktSerialTxtRole.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.isenabled", "是否啟用", "Entity", "TaktSerialTxtRole.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.remark", "Remark", "Entity", "TaktSerialTxtRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.remark", "備考", "Entity", "TaktSerialTxtRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.remark", "备注", "Entity", "TaktSerialTxtRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.remark", "備註", "Entity", "TaktSerialTxtRole.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.rolecode", "Role Code", "Entity", "TaktSerialTxtRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.rolecode", "ロールコード", "Entity", "TaktSerialTxtRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.rolecode", "角色编码", "Entity", "TaktSerialTxtRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.rolecode", "角色編碼", "Entity", "TaktSerialTxtRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.rolename", "Role name", "Entity", "TaktSerialTxtRole.RoleName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.rolename", "ロール名", "Entity", "TaktSerialTxtRole.RoleName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.rolename", "角色名称", "Entity", "TaktSerialTxtRole.RoleName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.rolename", "角色名稱", "Entity", "TaktSerialTxtRole.RoleName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.sortorder", "Sort order", "Entity", "TaktSerialTxtRole.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.sortorder", "並び順", "Entity", "TaktSerialTxtRole.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.sortorder", "排序号", "Entity", "TaktSerialTxtRole.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.sortorder", "排序號", "Entity", "TaktSerialTxtRole.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.updatedat", "Update time", "Entity", "TaktSerialTxtRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.updatedat", "更新時間", "Entity", "TaktSerialTxtRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.updatedat", "更新时间", "Entity", "TaktSerialTxtRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.updatedat", "更新時間", "Entity", "TaktSerialTxtRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.updatedby", "Updater", "Entity", "TaktSerialTxtRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.updatedby", "更新者", "Entity", "TaktSerialTxtRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.updatedby", "更新人", "Entity", "TaktSerialTxtRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.updatedby", "更新人", "Entity", "TaktSerialTxtRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_role.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_role.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_role.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_role.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.createdat", "Creation Time", "Entity", "TaktSerialTxtRoleMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.createdat", "作成時間", "Entity", "TaktSerialTxtRoleMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.createdat", "创建时间", "Entity", "TaktSerialTxtRoleMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.createdat", "建立時間", "Entity", "TaktSerialTxtRoleMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.createdby", "Creator", "Entity", "TaktSerialTxtRoleMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.createdby", "作成者", "Entity", "TaktSerialTxtRoleMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.createdby", "创建人", "Entity", "TaktSerialTxtRoleMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.createdby", "建立人", "Entity", "TaktSerialTxtRoleMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.createdipaddr", "Created IP", "Entity", "TaktSerialTxtRoleMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.createdipaddr", "作成IP", "Entity", "TaktSerialTxtRoleMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtRoleMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtRoleMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.deletedat", "Delete time", "Entity", "TaktSerialTxtRoleMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.deletedat", "削除日時", "Entity", "TaktSerialTxtRoleMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.deletedat", "删除时间", "Entity", "TaktSerialTxtRoleMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.deletedat", "刪除時間", "Entity", "TaktSerialTxtRoleMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.deletedby", "Deleted by", "Entity", "TaktSerialTxtRoleMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.deletedby", "削除者", "Entity", "TaktSerialTxtRoleMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.deletedby", "删除人", "Entity", "TaktSerialTxtRoleMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.deletedby", "刪除人", "Entity", "TaktSerialTxtRoleMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtRoleMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtRoleMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtRoleMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtRoleMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.extfield", "Extra field", "Entity", "TaktSerialTxtRoleMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.extfield", "拡張フィールド", "Entity", "TaktSerialTxtRoleMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.extfield", "扩展字段", "Entity", "TaktSerialTxtRoleMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.extfield", "擴展欄位", "Entity", "TaktSerialTxtRoleMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.id", "Primary key ID", "Entity", "TaktSerialTxtRoleMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.id", "主キーID", "Entity", "TaktSerialTxtRoleMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.id", "主键 Id", "Entity", "TaktSerialTxtRoleMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.id", "主鍵 Id", "Entity", "TaktSerialTxtRoleMenu.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.isdeleted", "Deleted", "Entity", "TaktSerialTxtRoleMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.isdeleted", "削除済み", "Entity", "TaktSerialTxtRoleMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.isdeleted", "是否删除", "Entity", "TaktSerialTxtRoleMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.isdeleted", "是否刪除", "Entity", "TaktSerialTxtRoleMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.isgranted", "Granted", "Entity", "TaktSerialTxtRoleMenu.IsGranted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.isgranted", "付与済みかどうか", "Entity", "TaktSerialTxtRoleMenu.IsGranted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.isgranted", "是否授予", "Entity", "TaktSerialTxtRoleMenu.IsGranted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.isgranted", "是否授予", "Entity", "TaktSerialTxtRoleMenu.IsGranted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.menucode", "Menu code", "Entity", "TaktSerialTxtRoleMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.menucode", "メニューコード", "Entity", "TaktSerialTxtRoleMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.menucode", "菜单编码", "Entity", "TaktSerialTxtRoleMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.menucode", "選單編碼", "Entity", "TaktSerialTxtRoleMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.remark", "Remark", "Entity", "TaktSerialTxtRoleMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.remark", "備考", "Entity", "TaktSerialTxtRoleMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.remark", "备注", "Entity", "TaktSerialTxtRoleMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.remark", "備註", "Entity", "TaktSerialTxtRoleMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.rolecode", "Role Code", "Entity", "TaktSerialTxtRoleMenu.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.rolecode", "ロールコード", "Entity", "TaktSerialTxtRoleMenu.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.rolecode", "角色编码", "Entity", "TaktSerialTxtRoleMenu.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.rolecode", "角色編碼", "Entity", "TaktSerialTxtRoleMenu.RoleCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.updatedat", "Update time", "Entity", "TaktSerialTxtRoleMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.updatedat", "更新時間", "Entity", "TaktSerialTxtRoleMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.updatedat", "更新时间", "Entity", "TaktSerialTxtRoleMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.updatedat", "更新時間", "Entity", "TaktSerialTxtRoleMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.updatedby", "Updater", "Entity", "TaktSerialTxtRoleMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.updatedby", "更新者", "Entity", "TaktSerialTxtRoleMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.updatedby", "更新人", "Entity", "TaktSerialTxtRoleMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.updatedby", "更新人", "Entity", "TaktSerialTxtRoleMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_rolemenu.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtRoleMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_rolemenu.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtRoleMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtRoleMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtRoleMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.createdat", "Creation Time", "Entity", "TaktSerialTxtTranslation.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.createdat", "作成時間", "Entity", "TaktSerialTxtTranslation.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.createdat", "创建时间", "Entity", "TaktSerialTxtTranslation.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.createdat", "建立時間", "Entity", "TaktSerialTxtTranslation.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.createdby", "Creator", "Entity", "TaktSerialTxtTranslation.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.createdby", "作成者", "Entity", "TaktSerialTxtTranslation.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.createdby", "创建人", "Entity", "TaktSerialTxtTranslation.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.createdby", "建立人", "Entity", "TaktSerialTxtTranslation.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.createdipaddr", "Created IP", "Entity", "TaktSerialTxtTranslation.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.createdipaddr", "作成IP", "Entity", "TaktSerialTxtTranslation.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtTranslation.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtTranslation.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.deletedat", "Delete time", "Entity", "TaktSerialTxtTranslation.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.deletedat", "削除日時", "Entity", "TaktSerialTxtTranslation.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.deletedat", "删除时间", "Entity", "TaktSerialTxtTranslation.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.deletedat", "刪除時間", "Entity", "TaktSerialTxtTranslation.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.deletedby", "Deleted by", "Entity", "TaktSerialTxtTranslation.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.deletedby", "削除者", "Entity", "TaktSerialTxtTranslation.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.deletedby", "删除人", "Entity", "TaktSerialTxtTranslation.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.deletedby", "刪除人", "Entity", "TaktSerialTxtTranslation.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtTranslation.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtTranslation.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtTranslation.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtTranslation.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.description", "Description", "Entity", "TaktSerialTxtTranslation.Description"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.description", "説明", "Entity", "TaktSerialTxtTranslation.Description"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.description", "说明", "Entity", "TaktSerialTxtTranslation.Description"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.description", "說明", "Entity", "TaktSerialTxtTranslation.Description"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.extfield", "Extra field", "Entity", "TaktSerialTxtTranslation.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.extfield", "拡張フィールド", "Entity", "TaktSerialTxtTranslation.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.extfield", "扩展字段", "Entity", "TaktSerialTxtTranslation.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.extfield", "擴展欄位", "Entity", "TaktSerialTxtTranslation.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.id", "Primary key ID", "Entity", "TaktSerialTxtTranslation.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.id", "主キーID", "Entity", "TaktSerialTxtTranslation.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.id", "主键 Id", "Entity", "TaktSerialTxtTranslation.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.id", "主鍵 Id", "Entity", "TaktSerialTxtTranslation.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.isdeleted", "Deleted", "Entity", "TaktSerialTxtTranslation.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.isdeleted", "削除済み", "Entity", "TaktSerialTxtTranslation.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.isdeleted", "是否删除", "Entity", "TaktSerialTxtTranslation.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.isdeleted", "是否刪除", "Entity", "TaktSerialTxtTranslation.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.culturecode", "Culture Code", "Entity", "TaktSerialTxtTranslation.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.culturecode", "言語コード", "Entity", "TaktSerialTxtTranslation.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.culturecode", "语言代码", "Entity", "TaktSerialTxtTranslation.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.culturecode", "語言代碼", "Entity", "TaktSerialTxtTranslation.CultureCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.module", "Module", "Entity", "TaktSerialTxtTranslation.Module"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.module", "モジュール", "Entity", "TaktSerialTxtTranslation.Module"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.module", "模块", "Entity", "TaktSerialTxtTranslation.Module"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.module", "模組", "Entity", "TaktSerialTxtTranslation.Module"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.remark", "Remark", "Entity", "TaktSerialTxtTranslation.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.remark", "備考", "Entity", "TaktSerialTxtTranslation.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.remark", "备注", "Entity", "TaktSerialTxtTranslation.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.remark", "備註", "Entity", "TaktSerialTxtTranslation.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.sortorder", "Sort order", "Entity", "TaktSerialTxtTranslation.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.sortorder", "並び順", "Entity", "TaktSerialTxtTranslation.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.sortorder", "排序号", "Entity", "TaktSerialTxtTranslation.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.sortorder", "排序號", "Entity", "TaktSerialTxtTranslation.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.transkey", "Translation Key", "Entity", "TaktSerialTxtTranslation.TransKey"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.transkey", "翻訳キー", "Entity", "TaktSerialTxtTranslation.TransKey"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.transkey", "翻译键", "Entity", "TaktSerialTxtTranslation.TransKey"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.transkey", "翻譯鍵", "Entity", "TaktSerialTxtTranslation.TransKey"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.transvalue", "Translation Value", "Entity", "TaktSerialTxtTranslation.TransValue"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.transvalue", "翻訳値", "Entity", "TaktSerialTxtTranslation.TransValue"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.transvalue", "翻译值", "Entity", "TaktSerialTxtTranslation.TransValue"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.transvalue", "翻譯值", "Entity", "TaktSerialTxtTranslation.TransValue"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.updatedat", "Update time", "Entity", "TaktSerialTxtTranslation.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.updatedat", "更新時間", "Entity", "TaktSerialTxtTranslation.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.updatedat", "更新时间", "Entity", "TaktSerialTxtTranslation.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.updatedat", "更新時間", "Entity", "TaktSerialTxtTranslation.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.updatedby", "Updater", "Entity", "TaktSerialTxtTranslation.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.updatedby", "更新者", "Entity", "TaktSerialTxtTranslation.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.updatedby", "更新人", "Entity", "TaktSerialTxtTranslation.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.updatedby", "更新人", "Entity", "TaktSerialTxtTranslation.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_translation.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtTranslation.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_translation.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtTranslation.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_translation.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtTranslation.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_translation.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtTranslation.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.avatar", "Avatar", "Entity", "TaktSerialTxtUser.Avatar"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.avatar", "アバター", "Entity", "TaktSerialTxtUser.Avatar"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.avatar", "头像", "Entity", "TaktSerialTxtUser.Avatar"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.avatar", "頭像", "Entity", "TaktSerialTxtUser.Avatar"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.createdat", "Creation Time", "Entity", "TaktSerialTxtUser.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.createdat", "作成時間", "Entity", "TaktSerialTxtUser.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.createdat", "创建时间", "Entity", "TaktSerialTxtUser.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.createdat", "建立時間", "Entity", "TaktSerialTxtUser.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.createdby", "Creator", "Entity", "TaktSerialTxtUser.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.createdby", "作成者", "Entity", "TaktSerialTxtUser.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.createdby", "创建人", "Entity", "TaktSerialTxtUser.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.createdby", "建立人", "Entity", "TaktSerialTxtUser.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.createdipaddr", "Created IP", "Entity", "TaktSerialTxtUser.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.createdipaddr", "作成IP", "Entity", "TaktSerialTxtUser.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtUser.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtUser.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.deletedat", "Delete time", "Entity", "TaktSerialTxtUser.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.deletedat", "削除日時", "Entity", "TaktSerialTxtUser.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.deletedat", "删除时间", "Entity", "TaktSerialTxtUser.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.deletedat", "刪除時間", "Entity", "TaktSerialTxtUser.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.deletedby", "Deleted by", "Entity", "TaktSerialTxtUser.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.deletedby", "削除者", "Entity", "TaktSerialTxtUser.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.deletedby", "删除人", "Entity", "TaktSerialTxtUser.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.deletedby", "刪除人", "Entity", "TaktSerialTxtUser.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtUser.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtUser.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtUser.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtUser.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.email", "Email address", "Entity", "TaktSerialTxtUser.Email"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.email", "メールアドレス", "Entity", "TaktSerialTxtUser.Email"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.email", "邮件地址", "Entity", "TaktSerialTxtUser.Email"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.email", "郵件地址", "Entity", "TaktSerialTxtUser.Email"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.displayname", "Display name", "Entity", "TaktSerialTxtUser.DisplayName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.displayname", "表示名", "Entity", "TaktSerialTxtUser.DisplayName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.displayname", "显示名称", "Entity", "TaktSerialTxtUser.DisplayName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.displayname", "顯示名稱", "Entity", "TaktSerialTxtUser.DisplayName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.extfield", "Extra field", "Entity", "TaktSerialTxtUser.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.extfield", "拡張フィールド", "Entity", "TaktSerialTxtUser.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.extfield", "扩展字段", "Entity", "TaktSerialTxtUser.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.extfield", "擴展欄位", "Entity", "TaktSerialTxtUser.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.id", "Primary key ID", "Entity", "TaktSerialTxtUser.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.id", "主キーID", "Entity", "TaktSerialTxtUser.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.id", "主键 Id", "Entity", "TaktSerialTxtUser.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.id", "主鍵 Id", "Entity", "TaktSerialTxtUser.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.isbuiltin", "Built-in", "Entity", "TaktSerialTxtUser.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.isbuiltin", "組み込みかどうか", "Entity", "TaktSerialTxtUser.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.isbuiltin", "是否内置", "Entity", "TaktSerialTxtUser.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.isbuiltin", "是否內置", "Entity", "TaktSerialTxtUser.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.isdeleted", "Deleted", "Entity", "TaktSerialTxtUser.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.isdeleted", "削除済み", "Entity", "TaktSerialTxtUser.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.isdeleted", "是否删除", "Entity", "TaktSerialTxtUser.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.isdeleted", "是否刪除", "Entity", "TaktSerialTxtUser.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.isenabled", "Enabled", "Entity", "TaktSerialTxtUser.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.isenabled", "有効かどうか", "Entity", "TaktSerialTxtUser.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.isenabled", "是否启用", "Entity", "TaktSerialTxtUser.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.isenabled", "是否啟用", "Entity", "TaktSerialTxtUser.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.passwordhash", "Password hash", "Entity", "TaktSerialTxtUser.PasswordHash"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.passwordhash", "パスワードハッシュ", "Entity", "TaktSerialTxtUser.PasswordHash"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.passwordhash", "密码哈希", "Entity", "TaktSerialTxtUser.PasswordHash"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.passwordhash", "密碼雜湊", "Entity", "TaktSerialTxtUser.PasswordHash"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.remark", "Remark", "Entity", "TaktSerialTxtUser.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.remark", "備考", "Entity", "TaktSerialTxtUser.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.remark", "备注", "Entity", "TaktSerialTxtUser.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.remark", "備註", "Entity", "TaktSerialTxtUser.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.sortorder", "Sort order", "Entity", "TaktSerialTxtUser.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.sortorder", "並び順", "Entity", "TaktSerialTxtUser.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.sortorder", "排序号", "Entity", "TaktSerialTxtUser.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.sortorder", "排序號", "Entity", "TaktSerialTxtUser.SortOrder"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.updatedat", "Update time", "Entity", "TaktSerialTxtUser.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.updatedat", "更新時間", "Entity", "TaktSerialTxtUser.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.updatedat", "更新时间", "Entity", "TaktSerialTxtUser.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.updatedat", "更新時間", "Entity", "TaktSerialTxtUser.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.updatedby", "Updater", "Entity", "TaktSerialTxtUser.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.updatedby", "更新者", "Entity", "TaktSerialTxtUser.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.updatedby", "更新人", "Entity", "TaktSerialTxtUser.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.updatedby", "更新人", "Entity", "TaktSerialTxtUser.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtUser.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtUser.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtUser.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtUser.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.username", "User name", "Entity", "TaktSerialTxtUser.UserName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.username", "ユーザー名", "Entity", "TaktSerialTxtUser.UserName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.username", "用户名", "Entity", "TaktSerialTxtUser.UserName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.username", "用戶名稱", "Entity", "TaktSerialTxtUser.UserName"),

        new("en-US", "entity.field.takt_wpf_serialtxt_user.usertype", "User type", "Entity", "TaktSerialTxtUser.UserType"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_user.usertype", "ユーザータイプ", "Entity", "TaktSerialTxtUser.UserType"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_user.usertype", "用户类型", "Entity", "TaktSerialTxtUser.UserType"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_user.usertype", "用戶類型", "Entity", "TaktSerialTxtUser.UserType"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.createdat", "Creation Time", "Entity", "TaktSerialTxtUserRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.createdat", "作成時間", "Entity", "TaktSerialTxtUserRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.createdat", "创建时间", "Entity", "TaktSerialTxtUserRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.createdat", "建立時間", "Entity", "TaktSerialTxtUserRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.createdby", "Creator", "Entity", "TaktSerialTxtUserRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.createdby", "作成者", "Entity", "TaktSerialTxtUserRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.createdby", "创建人", "Entity", "TaktSerialTxtUserRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.createdby", "建立人", "Entity", "TaktSerialTxtUserRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.createdipaddr", "Created IP", "Entity", "TaktSerialTxtUserRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.createdipaddr", "作成IP", "Entity", "TaktSerialTxtUserRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.createdipaddr", "创建 IP", "Entity", "TaktSerialTxtUserRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.createdipaddr", "建立 IP", "Entity", "TaktSerialTxtUserRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.deletedat", "Delete time", "Entity", "TaktSerialTxtUserRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.deletedat", "削除日時", "Entity", "TaktSerialTxtUserRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.deletedat", "删除时间", "Entity", "TaktSerialTxtUserRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.deletedat", "刪除時間", "Entity", "TaktSerialTxtUserRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.deletedby", "Deleted by", "Entity", "TaktSerialTxtUserRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.deletedby", "削除者", "Entity", "TaktSerialTxtUserRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.deletedby", "删除人", "Entity", "TaktSerialTxtUserRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.deletedby", "刪除人", "Entity", "TaktSerialTxtUserRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.deletedipaddr", "Delete IP", "Entity", "TaktSerialTxtUserRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.deletedipaddr", "IPを削除する", "Entity", "TaktSerialTxtUserRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.deletedipaddr", "删除IP", "Entity", "TaktSerialTxtUserRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.deletedipaddr", "刪除IP", "Entity", "TaktSerialTxtUserRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.extfield", "Extra field", "Entity", "TaktSerialTxtUserRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.extfield", "拡張フィールド", "Entity", "TaktSerialTxtUserRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.extfield", "扩展字段", "Entity", "TaktSerialTxtUserRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.extfield", "擴展欄位", "Entity", "TaktSerialTxtUserRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.id", "Primary key ID", "Entity", "TaktSerialTxtUserRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.id", "主キーID", "Entity", "TaktSerialTxtUserRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.id", "主键 Id", "Entity", "TaktSerialTxtUserRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.id", "主鍵 Id", "Entity", "TaktSerialTxtUserRole.Id"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.isdeleted", "Deleted", "Entity", "TaktSerialTxtUserRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.isdeleted", "削除済み", "Entity", "TaktSerialTxtUserRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.isdeleted", "是否删除", "Entity", "TaktSerialTxtUserRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.isdeleted", "是否刪除", "Entity", "TaktSerialTxtUserRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.remark", "Remark", "Entity", "TaktSerialTxtUserRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.remark", "備考", "Entity", "TaktSerialTxtUserRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.remark", "备注", "Entity", "TaktSerialTxtUserRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.remark", "備註", "Entity", "TaktSerialTxtUserRole.Remark"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.rolecode", "Role Code", "Entity", "TaktSerialTxtUserRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.rolecode", "ロールコード", "Entity", "TaktSerialTxtUserRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.rolecode", "角色编码", "Entity", "TaktSerialTxtUserRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.rolecode", "角色編碼", "Entity", "TaktSerialTxtUserRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.updatedat", "Update time", "Entity", "TaktSerialTxtUserRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.updatedat", "更新時間", "Entity", "TaktSerialTxtUserRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.updatedat", "更新时间", "Entity", "TaktSerialTxtUserRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.updatedat", "更新時間", "Entity", "TaktSerialTxtUserRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.updatedby", "Updater", "Entity", "TaktSerialTxtUserRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.updatedby", "更新者", "Entity", "TaktSerialTxtUserRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.updatedby", "更新人", "Entity", "TaktSerialTxtUserRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.updatedby", "更新人", "Entity", "TaktSerialTxtUserRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.updatedipaddr", "Update IP", "Entity", "TaktSerialTxtUserRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.updatedipaddr", "IPの更新", "Entity", "TaktSerialTxtUserRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtUserRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.updatedipaddr", "更新IP", "Entity", "TaktSerialTxtUserRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_serialtxt_userrole.username", "User name", "Entity", "TaktSerialTxtUserRole.UserName"),
        new("ja-JP", "entity.field.takt_wpf_serialtxt_userrole.username", "ユーザー名", "Entity", "TaktSerialTxtUserRole.UserName"),
        new("zh-CN", "entity.field.takt_wpf_serialtxt_userrole.username", "用户名", "Entity", "TaktSerialTxtUserRole.UserName"),
        new("zh-HK", "entity.field.takt_wpf_serialtxt_userrole.username", "用戶名稱", "Entity", "TaktSerialTxtUserRole.UserName"),

        new("en-US", "entity.role.enduser", "End user", "User", "角色用户"),
        new("ja-JP", "entity.role.enduser", "エンドユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.enduser", "终端用户", "User", "角色用户"),
        new("zh-HK", "entity.role.enduser", "終端用戶", "User", "角色用户"),

        new("en-US", "entity.role.guest", "Guest user", "User", "角色用户"),
        new("ja-JP", "entity.role.guest", "ゲストユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.guest", "来宾用户", "User", "角色用户"),
        new("zh-HK", "entity.role.guest", "來賓用戶", "User", "角色用户"),

        new("en-US", "entity.role.super", "Super user", "User", "角色用户"),
        new("ja-JP", "entity.role.super", "スーパーユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.super", "超级用户", "User", "角色用户"),
        new("zh-HK", "entity.role.super", "超級用戶", "User", "角色用户"),

        new("en-US", "entity.table.dtasset_scanner_up", "Outbound upload table", "Entity", "TaktDtassetScannerUp"),
        new("ja-JP", "entity.table.dtasset_scanner_up", "出庫アップロード表", "Entity", "TaktDtassetScannerUp"),
        new("zh-CN", "entity.table.dtasset_scanner_up", "出库上传表", "Entity", "TaktDtassetScannerUp"),
        new("zh-HK", "entity.table.dtasset_scanner_up", "出庫上傳表", "Entity", "TaktDtassetScannerUp"),

        new("en-US", "entity.table.takt_wpf_serialtxt", "Finished product serial number", "Entity", "TaktSerialTxt"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt", "完成品のシリアルナンバー", "Entity", "TaktSerialTxt"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt", "成品序号", "Entity", "TaktSerialTxt"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt", "成品序號", "Entity", "TaktSerialTxt"),

        new("en-US", "entity.table.takt_wpf_serialtxt_filelog", "File log table", "Entity", "TaktSerialTxtFileLog"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_filelog", "ファイルログテーブル", "Entity", "TaktSerialTxtFileLog"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_filelog", "文件日志表", "Entity", "TaktSerialTxtFileLog"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_filelog", "檔案日誌表", "Entity", "TaktSerialTxtFileLog"),

        new("en-US", "entity.table.takt_wpf_serialtxt_culture", "Culture Information Table", "Entity", "TaktSerialTxtCulture"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_culture", "言語情報表", "Entity", "TaktSerialTxtCulture"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_culture", "语言信息表", "Entity", "TaktSerialTxtCulture"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_culture", "語言資訊表", "Entity", "TaktSerialTxtCulture"),

        new("en-US", "entity.table.takt_wpf_serialtxt_operlog", "Operation log table", "Entity", "TaktSerialTxtOperLog"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_operlog", "操作ログテーブル", "Entity", "TaktSerialTxtOperLog"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_operlog", "操作日志表", "Entity", "TaktSerialTxtOperLog"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_operlog", "操作日誌表", "Entity", "TaktSerialTxtOperLog"),

        new("en-US", "entity.table.takt_wpf_serialtxt_menu", "Menu information table", "Entity", "TaktSerialTxtMenu"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_menu", "メニュー情報表", "Entity", "TaktSerialTxtMenu"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_menu", "系统菜单表", "Entity", "TaktSerialTxtMenu"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_menu", "系統選單表", "Entity", "TaktSerialTxtMenu"),

        new("en-US", "entity.table.takt_wpf_serialtxt_role", "Role information table", "Entity", "TaktSerialTxtRole"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_role", "ロール情報テーブル", "Entity", "TaktSerialTxtRole"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_role", "系统角色表", "Entity", "TaktSerialTxtRole"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_role", "系統角色表", "Entity", "TaktSerialTxtRole"),

        new("en-US", "entity.table.takt_wpf_serialtxt_rolemenu", "Role Menus table", "Entity", "TaktSerialTxtRoleMenu"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_rolemenu", "ロールメニュー表", "Entity", "TaktSerialTxtRoleMenu"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_rolemenu", "角色菜单表", "Entity", "TaktSerialTxtRoleMenu"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_rolemenu", "角色選單表", "Entity", "TaktSerialTxtRoleMenu"),

        new("en-US", "entity.table.takt_wpf_serialtxt_translation", "Translation information table", "Entity", "TaktSerialTxtTranslation"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_translation", "翻訳情報テーブル", "Entity", "TaktSerialTxtTranslation"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_translation", "翻译信息表", "Entity", "TaktSerialTxtTranslation"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_translation", "翻譯資訊表", "Entity", "TaktSerialTxtTranslation"),

        new("en-US", "entity.table.takt_wpf_serialtxt_user", "User information table", "Entity", "TaktSerialTxtUser"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_user", "ユーザー情報表", "Entity", "TaktSerialTxtUser"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_user", "系统用户表", "Entity", "TaktSerialTxtUser"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_user", "系統用戶表", "Entity", "TaktSerialTxtUser"),

        new("en-US", "entity.table.takt_wpf_serialtxt_userrole", "User Roles table", "Entity", "TaktSerialTxtUserRole"),
        new("ja-JP", "entity.table.takt_wpf_serialtxt_userrole", "ユーザーロールテーブル", "Entity", "TaktSerialTxtUserRole"),
        new("zh-CN", "entity.table.takt_wpf_serialtxt_userrole", "用户角色表", "Entity", "TaktSerialTxtUserRole"),
        new("zh-HK", "entity.table.takt_wpf_serialtxt_userrole", "用戶角色表", "Entity", "TaktSerialTxtUserRole"),

        new("en-US", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100313", "100313", "User", "用户显示名称"),

        new("en-US", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100315", "100315", "User", "用户显示名称"),

        new("en-US", "entity.user.admin", "Administrator", "User", "用户显示名称"),
        new("ja-JP", "entity.user.admin", "管理者", "User", "用户显示名称"),
        new("zh-CN", "entity.user.admin", "管理员", "User", "用户显示名称"),
        new("zh-HK", "entity.user.admin", "管理員", "User", "用户显示名称"),

        new("en-US", "entity.user.guest", "Guest user", "User", "用户显示名称"),
        new("ja-JP", "entity.user.guest", "ゲストユーザー", "User", "用户显示名称"),
        new("zh-CN", "entity.user.guest", "来宾用户", "User", "用户显示名称"),
        new("zh-HK", "entity.user.guest", "來賓用戶", "User", "用户显示名称"),

        new("en-US", "culture.name.en_us", "English", "Culture", "语言名称"),
        new("ja-JP", "culture.name.en_us", "英語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.en_us", "英语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.en_us", "英語", "Culture", "语言名称"),

        new("en-US", "culture.name.ja_jp", "Japanese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.ja_jp", "日本語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.ja_jp", "日语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.ja_jp", "日語", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_cn", "Simplified Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_cn", "簡体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_cn", "简体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_cn", "簡體中文", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_hk", "Traditional Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_hk", "繁体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_hk", "繁体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_hk", "繁體中文", "Culture", "语言名称"),

        new("en-US", "dict.currency.usd", "USD - US dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.usd", "USD - 米ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.usd", "USD - 美元", "Dict", "货币"),
        new("zh-HK", "dict.currency.usd", "USD - 美元", "Dict", "货币"),

        new("en-US", "dict.currency.cny", "CNY - Chinese yuan", "Dict", "货币"),
        new("ja-JP", "dict.currency.cny", "CNY - 人民元", "Dict", "货币"),
        new("zh-CN", "dict.currency.cny", "CNY - 人民币", "Dict", "货币"),
        new("zh-HK", "dict.currency.cny", "CNY - 人民幣", "Dict", "货币"),

        new("en-US", "dict.currency.jpy", "JPY - Japanese yen", "Dict", "货币"),
        new("ja-JP", "dict.currency.jpy", "JPY - 日本円", "Dict", "货币"),
        new("zh-CN", "dict.currency.jpy", "JPY - 日元", "Dict", "货币"),
        new("zh-HK", "dict.currency.jpy", "JPY - 日圓", "Dict", "货币"),

        new("en-US", "dict.currency.hkd", "HKD - Hong Kong dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.hkd", "HKD - 香港ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),
        new("zh-HK", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),

        new("en-US", "dict.currency.eur", "EUR - Euro", "Dict", "货币"),
        new("ja-JP", "dict.currency.eur", "EUR - ユーロ", "Dict", "货币"),
        new("zh-CN", "dict.currency.eur", "EUR - 欧元", "Dict", "货币"),
        new("zh-HK", "dict.currency.eur", "EUR - 歐元", "Dict", "货币"),

        new("en-US", "dict.currency.gbp", "GBP - British pound", "Dict", "货币"),
        new("ja-JP", "dict.currency.gbp", "GBP - 英ポンド", "Dict", "货币"),
        new("zh-CN", "dict.currency.gbp", "GBP - 英镑", "Dict", "货币"),
        new("zh-HK", "dict.currency.gbp", "GBP - 英鎊", "Dict", "货币"),

        new("en-US", "dict.currency.twd", "TWD - New Taiwan dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.twd", "TWD - 新台湾ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.twd", "TWD - 新台币", "Dict", "货币"),
        new("zh-HK", "dict.currency.twd", "TWD - 新台幣", "Dict", "货币"),

        new("en-US", "dict.currency.mop", "MOP - Macanese pataca", "Dict", "货币"),
        new("ja-JP", "dict.currency.mop", "MOP - マカオ・パタカ", "Dict", "货币"),
        new("zh-CN", "dict.currency.mop", "MOP - 澳门元", "Dict", "货币"),
        new("zh-HK", "dict.currency.mop", "MOP - 澳門元", "Dict", "货币"),

        new("en-US", "dict.currency.krw", "KRW - South Korean won", "Dict", "货币"),
        new("ja-JP", "dict.currency.krw", "KRW - 韓国ウォン", "Dict", "货币"),
        new("zh-CN", "dict.currency.krw", "KRW - 韩元", "Dict", "货币"),
        new("zh-HK", "dict.currency.krw", "KRW - 韓圜", "Dict", "货币"),

        new("en-US", "dict.currency.sgd", "SGD - Singapore dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.sgd", "SGD - シンガポールドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),
        new("zh-HK", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),

        new("en-US", "dict.currency.thb", "THB - Thai baht", "Dict", "货币"),
        new("ja-JP", "dict.currency.thb", "THB - タイバーツ", "Dict", "货币"),
        new("zh-CN", "dict.currency.thb", "THB - 泰铢", "Dict", "货币"),
        new("zh-HK", "dict.currency.thb", "THB - 泰銖", "Dict", "货币"),

        new("en-US", "dict.currency.myr", "MYR - Malaysian ringgit", "Dict", "货币"),
        new("ja-JP", "dict.currency.myr", "MYR - マレーシアリンギット", "Dict", "货币"),
        new("zh-CN", "dict.currency.myr", "MYR - 马来西亚林吉特", "Dict", "货币"),
        new("zh-HK", "dict.currency.myr", "MYR - 馬來西亞令吉", "Dict", "货币"),

        new("en-US", "dict.currency.vnd", "VND - Vietnamese dong", "Dict", "货币"),
        new("ja-JP", "dict.currency.vnd", "VND - ベトナムドン", "Dict", "货币"),
        new("zh-CN", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),

        new("en-US", "dict.currency.idr", "IDR - Indonesian rupiah", "Dict", "货币"),
        new("ja-JP", "dict.currency.idr", "IDR - インドネシアルピア", "Dict", "货币"),
        new("zh-CN", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),

        new("en-US", "dict.currency.php", "PHP - Philippine peso", "Dict", "货币"),
        new("ja-JP", "dict.currency.php", "PHP - フィリピンペソ", "Dict", "货币"),
        new("zh-CN", "dict.currency.php", "PHP - 菲律宾比索", "Dict", "货币"),
        new("zh-HK", "dict.currency.php", "PHP - 菲律賓披索", "Dict", "货币"),

        new("en-US", "dict.currency.inr", "INR - Indian rupee", "Dict", "货币"),
        new("ja-JP", "dict.currency.inr", "INR - インドルピー", "Dict", "货币"),
        new("zh-CN", "dict.currency.inr", "INR - 印度卢比", "Dict", "货币"),
        new("zh-HK", "dict.currency.inr", "INR - 印度盧比", "Dict", "货币"),

        new("en-US", "dict.currency.aud", "AUD - Australian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.aud", "AUD - 豪ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),
        new("zh-HK", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),

        new("en-US", "dict.currency.cad", "CAD - Canadian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.cad", "CAD - カナダドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),
        new("zh-HK", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),

        new("en-US", "dict.currency.chf", "CHF - Swiss franc", "Dict", "货币"),
        new("ja-JP", "dict.currency.chf", "CHF - スイスフラン", "Dict", "货币"),
        new("zh-CN", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),
        new("zh-HK", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),

        new("en-US", "dict.calendar.gregorian", "Gregorian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.gregorian", "グレゴリオ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.gregorian", "公历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.gregorian", "公曆", "Dict", "历法"),

        new("en-US", "dict.calendar.japanese", "Japanese calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.japanese", "和暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.japanese", "日本和历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.japanese", "日本和曆", "Dict", "历法"),

        new("en-US", "dict.calendar.korean", "Korean calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.korean", "檀君紀元", "Dict", "历法"),
        new("zh-CN", "dict.calendar.korean", "韩国檀君纪年", "Dict", "历法"),
        new("zh-HK", "dict.calendar.korean", "韓國檀君紀年", "Dict", "历法"),

        new("en-US", "dict.calendar.thaibuddhist", "Thai Buddhist calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.thaibuddhist", "タイ仏暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.thaibuddhist", "泰国佛历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.thaibuddhist", "泰國佛曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hijri", "Hijri calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hijri", "ヒジュラ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hijri", "伊斯兰历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hijri", "伊斯蘭曆", "Dict", "历法"),

        new("en-US", "dict.calendar.umalqura", "Umm al-Qura calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.umalqura", "ウンム・アル＝クラー暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.umalqura", "乌姆库拉历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.umalqura", "烏姆庫拉曆", "Dict", "历法"),

        new("en-US", "dict.calendar.persian", "Persian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.persian", "ペルシャ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.persian", "波斯历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.persian", "波斯曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hebrew", "Hebrew calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hebrew", "ヘブライ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hebrew", "希伯来历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hebrew", "希伯來曆", "Dict", "历法"),

        new("en-US", "dict.transmodule.frontend", "Frontend - Frontend", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.frontend", "Frontend - フロントエンド", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.ui", "Ui - UI text", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.ui", "Ui - 画面文言", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.ui", "Ui - 界面文案", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.ui", "Ui - 介面文案", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.entity", "Entity - Entities and fields", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.entity", "Entity - エンティティと項目", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.entity", "Entity - 实体与字段", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.entity", "Entity - 實體與欄位", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.dict", "Dict - Dictionary data", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.dict", "Dict - 辞書データ", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.dict", "Dict - 字典数据", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.dict", "Dict - 字典資料", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.user", "User - Roles and users", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.user", "User - ロールとユーザー", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.user", "User - 角色与用户", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.user", "User - 角色與用戶", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.culture", "Culture - Culture names", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.culture", "Culture - 言語名", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.culture", "Culture - 语言名称", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.culture", "Culture - 語言名稱", "Dict", "翻译模块"),

    ];

    /// <summary>
    /// 生成实体翻译种子。
    /// </summary>
    /// <param name="startSort">
    /// 起始排序号。
    /// </param>
    /// <returns>
    /// 四语言翻译行。
    /// </returns>
    public static IReadOnlyList<TaktSerialTxtTranslation> Rows(int startSort)
    {
        var rows = new List<TaktSerialTxtTranslation>();
        var sort = startSort;
        foreach (var item in Texts)
            rows.Add(Row(item.CultureCode, item.Key, item.Value, item.Module, item.Description, sort++));

        return rows;
    }

    /// <summary>
    /// 构造一条翻译种子。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="transValue">
    /// 翻译值。
    /// </param>
    /// <param name="module">
    /// 模块。
    /// </param>
    /// <param name="description">
    /// 说明。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktSerialTxtTranslation Row(
        string cultureCode,
        string transKey,
        string transValue,
        string module,
        string description,
        int sortOrder) =>
        new()
        {
            CultureCode = cultureCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = module,
            Description = description,
            SortOrder = sortOrder
        };
}

/// <summary>
/// 一条实体翻译种子。
/// </summary>
/// <param name="CultureCode">
/// 语言代码。
/// </param>
/// <param name="Key">
/// 翻译键。
/// </param>
/// <param name="Value">
/// 译文。
/// </param>
/// <param name="Module">
/// 模块。
/// </param>
/// <param name="Description">
/// 说明。
/// </param>
internal readonly record struct TaktEntityText(string CultureCode, string Key, string Value, string Module, string Description);

