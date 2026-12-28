// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktMenuSeed.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：菜单信息初始化种子数据。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// SerialTxt 菜单信息初始化种子。
/// </summary>
/// <remarks>
/// MenuType 种子值：dir、menu、btn。
/// 顶级菜单 ParentId 为 1、MenuLevel 为 1：主页、系统设置、定时任务、报表、身份认证、本地化、系统日志、系统帮助。
/// 按钮行挂在所属菜单下，Permission 是该菜单需要的权限标识。
/// 菜单编码、翻译键、权限标识分别使用 DIR_/dir:、MENU_/menu:、BTN_/btn: 前缀。
/// </remarks>
public static class TaktMenuSeed
{
    /// <summary>
    /// 菜单信息种子。
    /// </summary>
    public static readonly TaktSerialTxtMenu[] Catalog =
    [
        Row(TaktPermCodes.MenuCodeHome, "主页", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuHome, 1, "entity.menu.serialtxt_home", "Home", 0),
        Row("DIR_SERIALTXT_SETTINGS", "系统设置", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuSettings, 10, "entity.dir.serialtxt_settings", "Settings", 0),
        Row("MENU_SERIALTXT_FTP", "FTP服务器", TaktMenuTypes.Menu, "DIR_SERIALTXT_SETTINGS", 2, TaktPermCodes.MenuFtp, 11, "entity.menu.serialtxt_ftp", "Ftp", 0),
        Row("BTN_SERIALTXT_FTP_TEST", "测试FTP", TaktMenuTypes.Button, "MENU_SERIALTXT_FTP", 3, TaktPermCodes.ActionFtpTest, 12, "entity.btn.serialtxt_ftp_test", null, 1),
        Row("MENU_SERIALTXT_DIRS", "工作目录", TaktMenuTypes.Menu, "DIR_SERIALTXT_SETTINGS", 2, TaktPermCodes.MenuDirs, 13, "entity.menu.serialtxt_dirs", "Dirs", 0),
        Row("BTN_SERIALTXT_DIRS_SWITCH", "切换工作目录", TaktMenuTypes.Button, "MENU_SERIALTXT_DIRS", 3, TaktPermCodes.ActionDirsSwitch, 14, "entity.btn.serialtxt_dirs_switch", null, 1),
        Row("MENU_SERIALTXT_PARAMS", "系统参数", TaktMenuTypes.Menu, "DIR_SERIALTXT_SETTINGS", 2, TaktPermCodes.MenuParams, 15, "entity.menu.serialtxt_params", "Params", 0),
        Row("BTN_SERIALTXT_PARAMS_TEST", "测试数据库连接", TaktMenuTypes.Button, "MENU_SERIALTXT_PARAMS", 3, TaktPermCodes.ActionSystemTest, 16, "entity.btn.serialtxt_params_test", null, 1),
        Row("MENU_SERIALTXT_PASSWORDS", "密码管理", TaktMenuTypes.Menu, "DIR_SERIALTXT_SETTINGS", 2, TaktPermCodes.MenuPasswords, 17, "entity.menu.serialtxt_passwords", "Passwords", 0),
        Row("BTN_SERIALTXT_PASSWORDS_DATABASE", "更新数据库密码", TaktMenuTypes.Button, "MENU_SERIALTXT_PASSWORDS", 3, TaktPermCodes.ActionPasswordsDatabase, 18, "entity.btn.serialtxt_passwords_database", null, 1),
        Row("BTN_SERIALTXT_PASSWORDS_FTP", "更新FTP密码", TaktMenuTypes.Button, "MENU_SERIALTXT_PASSWORDS", 3, TaktPermCodes.ActionPasswordsFtp, 19, "entity.btn.serialtxt_passwords_ftp", null, 1),
        Row("BTN_SERIALTXT_PASSWORDS_MAIL", "更新邮件密码", TaktMenuTypes.Button, "MENU_SERIALTXT_PASSWORDS", 3, TaktPermCodes.ActionPasswordsMail, 20, "entity.btn.serialtxt_passwords_mail", null, 1),
        Row("MENU_SERIALTXT_SCHEDULE", "定时任务", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuSchedule, 21, "entity.menu.serialtxt_schedule", "Schedule", 0),
        Row("BTN_SERIALTXT_SCHEDULE_TOGGLE", "启动或停止定时", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleToggle, 21, "entity.btn.serialtxt_schedule_toggle", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_RUN", "手工执行", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleRun, 22, "entity.btn.serialtxt_schedule_run", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_COMPRESS", "手工压缩", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleCompress, 23, "entity.btn.serialtxt_schedule_compress", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_QUERY", "查询执行日志", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleQuery, 24, "entity.btn.serialtxt_schedule_query", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_RESET", "重置执行日志", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleReset, 25, "entity.btn.serialtxt_schedule_reset", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_RELOAD", "刷新执行日志", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleReload, 26, "entity.btn.serialtxt_schedule_reload", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_DOWNLOAD", "内部下载", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleDownload, 27, "entity.btn.serialtxt_schedule_download", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_UPLOAD", "上传FTP", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleUpload, 28, "entity.btn.serialtxt_schedule_upload", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_SEND", "发送通知邮件", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleSend, 29, "entity.btn.serialtxt_schedule_send", null, 1),
        Row("MENU_SERIALTXT_REPORT", "报表", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuReport, 30, "entity.menu.serialtxt_report", "Report", 0),
        Row("BTN_SERIALTXT_REPORT_QUERY", "查询序号报表", TaktMenuTypes.Button, "MENU_SERIALTXT_REPORT", 2, TaktPermCodes.ActionReportQuery, 31, "entity.btn.serialtxt_report_query", null, 1),
        Row("BTN_SERIALTXT_REPORT_RESET", "重置序号报表", TaktMenuTypes.Button, "MENU_SERIALTXT_REPORT", 2, TaktPermCodes.ActionReportReset, 32, "entity.btn.serialtxt_report_reset", null, 1),
        Row("BTN_SERIALTXT_REPORT_RELOAD", "刷新序号报表", TaktMenuTypes.Button, "MENU_SERIALTXT_REPORT", 2, TaktPermCodes.ActionReportReload, 33, "entity.btn.serialtxt_report_reload", null, 1),
        Row("BTN_SERIALTXT_REPORT_DOWNLOAD", "下载序号报表", TaktMenuTypes.Button, "MENU_SERIALTXT_REPORT", 2, TaktPermCodes.ActionReportDownload, 34, "entity.btn.serialtxt_report_download", null, 1),
        Row(TaktPermCodes.MenuCodeIdentity, "身份认证", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuPerm, 40, "entity.dir.serialtxt_perm", "Perm", 0),
        Row("MENU_SERIALTXT_IDENTITY_USER", "系统用户", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUser, 41, "entity.menu.serialtxt_user", "User", 0),
        Row("BTN_SERIALTXT_IDENTITY_USER_QUERY", "系统用户查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserQuery, 42, "entity.btn.serialtxt_user_query", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_RESET", "系统用户重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserReset, 43, "entity.btn.serialtxt_user_reset", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_RELOAD", "系统用户刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserReload, 44, "entity.btn.serialtxt_user_reload", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_CREATE", "系统用户新增", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserCreate, 45, "entity.btn.serialtxt_user_create", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_UPDATE", "系统用户更新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserUpdate, 46, "entity.btn.serialtxt_user_update", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_DELETE", "系统用户删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserDelete, 47, "entity.btn.serialtxt_user_delete", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_IMPORT", "系统用户导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserImport, 48, "entity.btn.serialtxt_user_import", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_EXPORT", "系统用户导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserExport, 49, "entity.btn.serialtxt_user_export", null, 1),
        Row("MENU_SERIALTXT_IDENTITY_MENU", "系统菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuCatalog, 50, "entity.menu.serialtxt_menu", "Menu", 0),
        Row("BTN_SERIALTXT_IDENTITY_MENU_QUERY", "系统菜单查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuQuery, 51, "entity.btn.serialtxt_menu_query", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_RESET", "系统菜单重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReset, 52, "entity.btn.serialtxt_menu_reset", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_RELOAD", "系统菜单刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReload, 53, "entity.btn.serialtxt_menu_reload", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_CREATE", "系统菜单新增", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuCreate, 54, "entity.btn.serialtxt_menu_create", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_UPDATE", "系统菜单更新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuUpdate, 55, "entity.btn.serialtxt_menu_update", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_DELETE", "系统菜单删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuDelete, 56, "entity.btn.serialtxt_menu_delete", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_IMPORT", "系统菜单导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuImport, 57, "entity.btn.serialtxt_menu_import", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_EXPORT", "系统菜单导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuExport, 58, "entity.btn.serialtxt_menu_export", null, 1),
        Row("MENU_SERIALTXT_IDENTITY_ROLE", "系统角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRole, 59, "entity.menu.serialtxt_role", "Role", 0),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_QUERY", "系统角色查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleQuery, 60, "entity.btn.serialtxt_role_query", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_RESET", "系统角色重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReset, 61, "entity.btn.serialtxt_role_reset", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_RELOAD", "系统角色刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReload, 62, "entity.btn.serialtxt_role_reload", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_CREATE", "系统角色新增", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleCreate, 63, "entity.btn.serialtxt_role_create", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_UPDATE", "系统角色更新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleUpdate, 64, "entity.btn.serialtxt_role_update", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_DELETE", "系统角色删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleDelete, 65, "entity.btn.serialtxt_role_delete", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_IMPORT", "系统角色导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleImport, 66, "entity.btn.serialtxt_role_import", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_EXPORT", "系统角色导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleExport, 67, "entity.btn.serialtxt_role_export", null, 1),
        Row("MENU_SERIALTXT_IDENTITY_USERROLE", "用户角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUserRole, 68, "entity.menu.serialtxt_userrole", "UserRole", 0),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_QUERY", "用户角色查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleQuery, 69, "entity.btn.serialtxt_userrole_query", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_RESET", "用户角色重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReset, 70, "entity.btn.serialtxt_userrole_reset", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_RELOAD", "用户角色刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReload, 71, "entity.btn.serialtxt_userrole_reload", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_CREATE", "用户角色新增", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleCreate, 72, "entity.btn.serialtxt_userrole_create", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_UPDATE", "用户角色更新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleUpdate, 73, "entity.btn.serialtxt_userrole_update", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_DELETE", "用户角色删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleDelete, 74, "entity.btn.serialtxt_userrole_delete", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_IMPORT", "用户角色导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleImport, 75, "entity.btn.serialtxt_userrole_import", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_EXPORT", "用户角色导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleExport, 76, "entity.btn.serialtxt_userrole_export", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_ASSIGN", "用户角色分配", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleAssign, 77, "entity.btn.serialtxt_userrole_assign", null, 1),
        Row("MENU_SERIALTXT_IDENTITY_ROLEMENU", "角色菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRoleMenu, 78, "entity.menu.serialtxt_rolemenu", "RoleMenu", 0),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_QUERY", "角色菜单查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuQuery, 79, "entity.btn.serialtxt_rolemenu_query", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_RESET", "角色菜单重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReset, 80, "entity.btn.serialtxt_rolemenu_reset", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_RELOAD", "角色菜单刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReload, 81, "entity.btn.serialtxt_rolemenu_reload", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_CREATE", "角色菜单新增", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuCreate, 82, "entity.btn.serialtxt_rolemenu_create", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_UPDATE", "角色菜单更新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuUpdate, 83, "entity.btn.serialtxt_rolemenu_update", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_DELETE", "角色菜单删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuDelete, 84, "entity.btn.serialtxt_rolemenu_delete", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_IMPORT", "角色菜单导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuImport, 85, "entity.btn.serialtxt_rolemenu_import", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_EXPORT", "角色菜单导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuExport, 86, "entity.btn.serialtxt_rolemenu_export", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_GRANT", "角色菜单授权", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuGrant, 87, "entity.btn.serialtxt_rolemenu_grant", null, 1),
        Row(TaktPermCodes.MenuCodeLocale, "本地化", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLocale, 90, "entity.dir.serialtxt_locale", "Language", 0),
        Row("MENU_SERIALTXT_LANGUAGE", "本地化语言", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuLanguage, 91, "entity.menu.serialtxt_language", "Language", 0),
        Row("BTN_SERIALTXT_LANGUAGE_RELOAD", "本地化语言刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageReload, 92, "entity.btn.serialtxt_language_reload", null, 1),
        Row("BTN_SERIALTXT_LANGUAGE_QUERY", "本地化语言查询", TaktMenuTypes.Button, "MENU_SERIALTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageQuery, 93, "entity.btn.serialtxt_language_query", null, 1),
        Row("BTN_SERIALTXT_LANGUAGE_RESET", "本地化语言重置", TaktMenuTypes.Button, "MENU_SERIALTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageReset, 94, "entity.btn.serialtxt_language_reset", null, 1),
        Row("BTN_SERIALTXT_LANGUAGE_CREATE", "本地化语言新增", TaktMenuTypes.Button, "MENU_SERIALTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageCreate, 95, "entity.btn.serialtxt_language_create", null, 1),
        Row("BTN_SERIALTXT_LANGUAGE_UPDATE", "本地化语言更新", TaktMenuTypes.Button, "MENU_SERIALTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageUpdate, 96, "entity.btn.serialtxt_language_update", null, 1),
        Row("BTN_SERIALTXT_LANGUAGE_DELETE", "本地化语言删除", TaktMenuTypes.Button, "MENU_SERIALTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageDelete, 97, "entity.btn.serialtxt_language_delete", null, 1),
        Row("BTN_SERIALTXT_LANGUAGE_IMPORT", "本地化语言导入", TaktMenuTypes.Button, "MENU_SERIALTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageImport, 98, "entity.btn.serialtxt_language_import", null, 1),
        Row("BTN_SERIALTXT_LANGUAGE_EXPORT", "本地化语言导出", TaktMenuTypes.Button, "MENU_SERIALTXT_LANGUAGE", 3, TaktPermCodes.ActionLanguageExport, 99, "entity.btn.serialtxt_language_export", null, 1),
        Row("MENU_SERIALTXT_TRANSLATION", "本地化翻译", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuTranslation, 100, "entity.menu.serialtxt_translation", "Translation", 0),
        Row("BTN_SERIALTXT_TRANSLATION_RELOAD", "本地化翻译刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationReload, 101, "entity.btn.serialtxt_translation_reload", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_QUERY", "本地化翻译查询", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationQuery, 102, "entity.btn.serialtxt_translation_query", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_RESET", "本地化翻译重置", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationReset, 103, "entity.btn.serialtxt_translation_reset", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_CREATE", "本地化翻译新增", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationCreate, 104, "entity.btn.serialtxt_translation_create", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_UPDATE", "本地化翻译更新", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationUpdate, 105, "entity.btn.serialtxt_translation_update", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_DELETE", "本地化翻译删除", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationDelete, 106, "entity.btn.serialtxt_translation_delete", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_IMPORT", "本地化翻译导入", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationImport, 107, "entity.btn.serialtxt_translation_import", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_EXPORT", "本地化翻译导出", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationExport, 108, "entity.btn.serialtxt_translation_export", null, 1),
        Row("DIR_SERIALTXT_LOG", "系统日志", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLog, 110, "entity.dir.serialtxt_log", "Log", 0),
        Row("MENU_SERIALTXT_LOG_OPER", "操作日志", TaktMenuTypes.Menu, "DIR_SERIALTXT_LOG", 2, TaktPermCodes.MenuLogOper, 111, "entity.menu.serialtxt_log_oper", "OperLog", 0),
        Row("BTN_SERIALTXT_LOG_OPER_QUERY", "操作日志查询", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperQuery, 112, "entity.btn.serialtxt_log_oper_query", null, 1),
        Row("BTN_SERIALTXT_LOG_OPER_RESET", "操作日志重置", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperReset, 113, "entity.btn.serialtxt_log_oper_reset", null, 1),
        Row("BTN_SERIALTXT_LOG_OPER_RELOAD", "操作日志刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperReload, 114, "entity.btn.serialtxt_log_oper_reload", null, 1),
        Row("BTN_SERIALTXT_LOG_OPER_EXPORT", "操作日志导出", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperExport, 115, "entity.btn.serialtxt_log_oper_export", null, 1),
        Row("MENU_SERIALTXT_LOG_PROCESS", "处理日志", TaktMenuTypes.Menu, "DIR_SERIALTXT_LOG", 2, TaktPermCodes.MenuLogProcess, 116, "entity.menu.serialtxt_log_process", "ProcessLog", 0),
        Row("BTN_SERIALTXT_LOG_PROCESS_QUERY", "处理日志查询", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_PROCESS", 3, TaktPermCodes.ActionLogProcessQuery, 117, "entity.btn.serialtxt_log_process_query", null, 1),
        Row("BTN_SERIALTXT_LOG_PROCESS_RESET", "处理日志重置", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_PROCESS", 3, TaktPermCodes.ActionLogProcessReset, 118, "entity.btn.serialtxt_log_process_reset", null, 1),
        Row("BTN_SERIALTXT_LOG_PROCESS_RELOAD", "处理日志刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_PROCESS", 3, TaktPermCodes.ActionLogProcessReload, 119, "entity.btn.serialtxt_log_process_reload", null, 1),
        Row("BTN_SERIALTXT_LOG_PROCESS_EXPORT", "处理日志导出", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_PROCESS", 3, TaktPermCodes.ActionLogProcessExport, 120, "entity.btn.serialtxt_log_process_export", null, 1),
        Row("MENU_SERIALTXT_LOG_RUN", "运行日志", TaktMenuTypes.Menu, "DIR_SERIALTXT_LOG", 2, TaktPermCodes.MenuLogRun, 121, "entity.menu.serialtxt_log_run", "RuntimeLog", 0),
        Row("BTN_SERIALTXT_LOG_RUN_QUERY", "运行日志查询", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunQuery, 122, "entity.btn.serialtxt_log_run_query", null, 1),
        Row("BTN_SERIALTXT_LOG_RUN_RESET", "运行日志重置", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunReset, 123, "entity.btn.serialtxt_log_run_reset", null, 1),
        Row("BTN_SERIALTXT_LOG_RUN_RELOAD", "运行日志刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunReload, 124, "entity.btn.serialtxt_log_run_reload", null, 1),
        Row("BTN_SERIALTXT_LOG_RUN_EXPORT", "运行日志导出", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunExport, 125, "entity.btn.serialtxt_log_run_export", null, 1),
        Row(TaktPermCodes.MenuCodeHelp, "系统帮助", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuHelp, 130, "entity.dir.serialtxt_help", "Help", 0),
        Row("MENU_SERIALTXT_HELP_DOC", "查看文档", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpDoc, 131, "entity.menu.serialtxt_help_doc", "HelpView", 0),
        Row("MENU_SERIALTXT_HELP_LICENSE", "查看许可", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpLicense, 132, "entity.menu.serialtxt_help_license", "HelpLicense", 0),
        Row("MENU_SERIALTXT_HELP_ABOUT", "关于序号数据", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpAbout, 133, "entity.menu.serialtxt_help_about", "HelpAbout", 0),
        Row("MENU_SERIALTXT_SYSTEM", "系统信息", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuSystem, 134, "entity.menu.serialtxt_system", "System", 0),
        Row("BTN_SERIALTXT_SYSTEM_RELOAD", "系统信息刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_SYSTEM", 3, TaktPermCodes.ActionSystemReload, 135, "entity.btn.serialtxt_system_reload", null, 1)
    ];

    /// <summary>
    /// 构造一条菜单种子。
    /// </summary>
    /// <param name="menuCode">
    /// 菜单编码。
    /// </param>
    /// <param name="menuName">
    /// 菜单名称。
    /// </param>
    /// <param name="menuType">
    /// 菜单类型编码。
    /// </param>
    /// <param name="parentCode">
    /// 父菜单编码，仅用于拼 MenuPath。顶级菜单为空，ParentId 写 1。
    /// </param>
    /// <param name="menuLevel">
    /// 菜单层级。
    /// </param>
    /// <param name="permission">
    /// 权限编码。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <param name="i18nKey">
    /// 多语言键。
    /// </param>
    /// <param name="routePath">
    /// 路由路径。
    /// </param>
    /// <param name="isLeaf">
    /// 1=叶子，0=非叶子。
    /// </param>
    /// <param name="isVisible">
    /// 1=可见，0=隐藏。
    /// </param>
    /// <returns>
    /// 菜单种子行。
    /// </returns>
    private static TaktSerialTxtMenu Row(
        string menuCode,
        string menuName,
        string menuType,
        string? parentCode,
        int menuLevel,
        string permission,
        int sortOrder,
        string i18nKey,
        string? routePath,
        int isLeaf,
        int isVisible = 1) => new()
    {
        MenuCode = menuCode,
        MenuName = menuName,
        I18nKey = i18nKey,
        ParentId = TaktPermCodes.RootParentId,
        MenuLevel = menuLevel,
        MenuPath = parentCode is null ? menuCode : parentCode + "/" + menuCode,
        IsLeaf = isLeaf,
        MenuType = menuType,
        Permission = permission,
        RoutePath = routePath,
        IsVisible = isVisible,
        IsBuiltin = 1,
        SortOrder = sortOrder,
        IsEnabled = 1
    };

    /// <summary>
    /// 按种子层级与已写入行解析父菜单 Id。
    /// </summary>
    /// <param name="item">
    /// 菜单种子行。
    /// </param>
    /// <param name="idByCode">
    /// 菜单编码到主键 Id。
    /// </param>
    /// <returns>
    /// 父菜单 Id。顶级菜单为 1。
    /// </returns>
    public static long ResolveParentId(TaktSerialTxtMenu item, IReadOnlyDictionary<string, long> idByCode)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(idByCode);
        if (item.MenuLevel <= 1)
            return TaktPermCodes.RootParentId;

        var path = item.MenuPath ?? string.Empty;
        var slash = path.LastIndexOf('/');
        if (slash <= 0)
            return TaktPermCodes.RootParentId;

        var parentCode = path[..slash];
        return idByCode.TryGetValue(parentCode, out var parentId) && parentId > 0
            ? parentId
            : TaktPermCodes.RootParentId;
    }
}
