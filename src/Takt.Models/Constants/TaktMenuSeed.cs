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
        Row(TaktPermCodes.MenuCodeHome, "主页", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuHome, 1, "ui.text.home.menu", "Home", 0),
        Row("DIR_SERIALTXT_SETTINGS", "系统设置", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuSettings, 10, "ui.text.systemsettings.menu", "Settings", 0),
        Row("MENU_SERIALTXT_FTP", "FTP服务器", TaktMenuTypes.Menu, "DIR_SERIALTXT_SETTINGS", 2, TaktPermCodes.MenuFtp, 11, "ui.text.ftpserver.menu", "Ftp", 0),
        Row("BTN_SERIALTXT_FTP_TEST", "测试", TaktMenuTypes.Button, "MENU_SERIALTXT_FTP", 3, TaktPermCodes.ActionFtpTest, 12, "ui.text.test.label", null, 1),
        Row("MENU_SERIALTXT_DIRS", "工作目录", TaktMenuTypes.Menu, "DIR_SERIALTXT_SETTINGS", 2, TaktPermCodes.MenuDirs, 13, "ui.text.workingdirectory.menu", "Dirs", 0),
        Row("BTN_SERIALTXT_DIRS_SWITCH", "切换", TaktMenuTypes.Button, "MENU_SERIALTXT_DIRS", 3, TaktPermCodes.ActionDirsSwitch, 14, "ui.text.switch.label", null, 1),
        Row("MENU_SERIALTXT_PARAMS", "系统参数", TaktMenuTypes.Menu, "DIR_SERIALTXT_SETTINGS", 2, TaktPermCodes.MenuParams, 15, "ui.text.systemparameters.menu", "Params", 0),
        Row("BTN_SERIALTXT_PARAMS_TEST", "测试", TaktMenuTypes.Button, "MENU_SERIALTXT_PARAMS", 3, TaktPermCodes.ActionSystemTest, 16, "ui.text.test.label", null, 1),
        Row("MENU_SERIALTXT_PASSWORDS", "密码管理", TaktMenuTypes.Menu, "DIR_SERIALTXT_SETTINGS", 2, TaktPermCodes.MenuPasswords, 17, "ui.text.passwordmanagement.menu", "Passwords", 0),
        Row("BTN_SERIALTXT_PASSWORDS_DATABASE", "更新", TaktMenuTypes.Button, "MENU_SERIALTXT_PASSWORDS", 3, TaktPermCodes.ActionPasswordsDatabase, 18, "ui.text.updatedatabasepassword.label", null, 1),
        Row("BTN_SERIALTXT_PASSWORDS_FTP", "更新", TaktMenuTypes.Button, "MENU_SERIALTXT_PASSWORDS", 3, TaktPermCodes.ActionPasswordsFtp, 19, "ui.text.updatedatabasepassword.label", null, 1),
        Row("BTN_SERIALTXT_PASSWORDS_MAIL", "更新", TaktMenuTypes.Button, "MENU_SERIALTXT_PASSWORDS", 3, TaktPermCodes.ActionPasswordsMail, 20, "ui.text.updatedatabasepassword.label", null, 1),
        Row("MENU_SERIALTXT_SCHEDULE", "定时任务", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuSchedule, 21, "ui.text.scheduledtasks.menu", "Schedule", 0),
        Row("BTN_SERIALTXT_SCHEDULE_TOGGLE", "定时", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleToggle, 21, "ui.text.timing.message", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_RUN", "执行", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleRun, 22, "ui.text.execute.label", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_COMPRESS", "压缩", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleCompress, 23, "ui.text.compression2.label", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleQuery, 24, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleReset, 25, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleReload, 26, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_DOWNLOAD", "下载", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleDownload, 27, "ui.text.download.label", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_UPLOAD", "上传", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleUpload, 28, "ui.text.upload.hint", null, 1),
        Row("BTN_SERIALTXT_SCHEDULE_SEND", "发送", TaktMenuTypes.Button, "MENU_SERIALTXT_SCHEDULE", 2, TaktPermCodes.ActionScheduleSend, 29, "ui.text.send.label", null, 1),
        Row("MENU_SERIALTXT_REPORT", "报表", TaktMenuTypes.Menu, null, 1, TaktPermCodes.MenuReport, 30, "ui.text.serialnumberreport.menu", "Report", 0),
        Row("BTN_SERIALTXT_REPORT_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_REPORT", 2, TaktPermCodes.ActionReportQuery, 31, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_REPORT_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_REPORT", 2, TaktPermCodes.ActionReportReset, 32, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_REPORT_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_REPORT", 2, TaktPermCodes.ActionReportReload, 33, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_REPORT_DOWNLOAD", "下载", TaktMenuTypes.Button, "MENU_SERIALTXT_REPORT", 2, TaktPermCodes.ActionReportDownload, 34, "ui.text.download.label", null, 1),
        Row(TaktPermCodes.MenuCodeIdentity, "身份认证", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuPerm, 40, "ui.text.permissionmanagement.menu", "Perm", 0),
        Row("MENU_SERIALTXT_IDENTITY_USER", "系统用户", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUser, 41, "ui.text.user.title", "User", 0),
        Row("BTN_SERIALTXT_IDENTITY_USER_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserQuery, 42, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserReset, 43, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserReload, 44, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_CREATE", "新建", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserCreate, 45, "ui.text.new.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserUpdate, 46, "ui.text.edit.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserDelete, 47, "ui.text.delete.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserImport, 48, "ui.text.import.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USER_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USER", 3, TaktPermCodes.ActionUserExport, 49, "ui.text.export.label", null, 1),
        Row("MENU_SERIALTXT_IDENTITY_MENU", "系统菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuCatalog, 50, "ui.text.permission.title", "Menu", 0),
        Row("BTN_SERIALTXT_IDENTITY_MENU_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuQuery, 51, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReset, 52, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuReload, 53, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_CREATE", "新建", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuCreate, 54, "ui.text.new.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuUpdate, 55, "ui.text.edit.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuDelete, 56, "ui.text.delete.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuImport, 57, "ui.text.import.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_MENU_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_MENU", 3, TaktPermCodes.ActionMenuExport, 58, "ui.text.export.label", null, 1),
        Row("MENU_SERIALTXT_IDENTITY_ROLE", "系统角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRole, 59, "ui.text.role.title", "Role", 0),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleQuery, 60, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReset, 61, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleReload, 62, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_CREATE", "新建", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleCreate, 63, "ui.text.new.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleUpdate, 64, "ui.text.edit.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleDelete, 65, "ui.text.delete.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleImport, 66, "ui.text.import.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLE_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLE", 3, TaktPermCodes.ActionRoleExport, 67, "ui.text.export.label", null, 1),
        Row("MENU_SERIALTXT_IDENTITY_USERROLE", "用户角色", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuUserRole, 68, "ui.text.userrole.title", "UserRole", 0),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleQuery, 69, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReset, 70, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleReload, 71, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_CREATE", "新建", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleCreate, 72, "ui.text.new.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleUpdate, 73, "ui.text.edit.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleDelete, 74, "ui.text.delete.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleImport, 75, "ui.text.import.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleExport, 76, "ui.text.export.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_USERROLE_ASSIGN", "分配", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_USERROLE", 3, TaktPermCodes.ActionUserRoleAssign, 77, "ui.text.allocate.label", null, 1),
        Row("MENU_SERIALTXT_IDENTITY_ROLEMENU", "角色菜单", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeIdentity, 2, TaktPermCodes.MenuRoleMenu, 78, "ui.text.roleperms.title", "RoleMenu", 0),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuQuery, 79, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReset, 80, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuReload, 81, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_CREATE", "新建", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuCreate, 82, "ui.text.new.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuUpdate, 83, "ui.text.edit.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuDelete, 84, "ui.text.delete.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuImport, 85, "ui.text.import.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuExport, 86, "ui.text.export.label", null, 1),
        Row("BTN_SERIALTXT_IDENTITY_ROLEMENU_GRANT", "分配", TaktMenuTypes.Button, "MENU_SERIALTXT_IDENTITY_ROLEMENU", 3, TaktPermCodes.ActionRoleMenuGrant, 87, "ui.text.allocate.label", null, 1),
        Row(TaktPermCodes.MenuCodeLocale, "本地化", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLocale, 90, "ui.text.cultureandtranslation.menu", "Culture", 0),
        Row("MENU_SERIALTXT_CULTURE", "本地化语言", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuCulture, 91, "ui.text.culture.title", "Culture", 0),
        Row("BTN_SERIALTXT_CULTURE_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_CULTURE", 3, TaktPermCodes.ActionCultureReload, 92, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_CULTURE_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_CULTURE", 3, TaktPermCodes.ActionCultureQuery, 93, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_CULTURE_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_CULTURE", 3, TaktPermCodes.ActionCultureReset, 94, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_CULTURE_CREATE", "新建", TaktMenuTypes.Button, "MENU_SERIALTXT_CULTURE", 3, TaktPermCodes.ActionCultureCreate, 95, "ui.text.new.label", null, 1),
        Row("BTN_SERIALTXT_CULTURE_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SERIALTXT_CULTURE", 3, TaktPermCodes.ActionCultureUpdate, 96, "ui.text.edit.label", null, 1),
        Row("BTN_SERIALTXT_CULTURE_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_CULTURE", 3, TaktPermCodes.ActionCultureDelete, 97, "ui.text.delete.label", null, 1),
        Row("BTN_SERIALTXT_CULTURE_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SERIALTXT_CULTURE", 3, TaktPermCodes.ActionCultureImport, 98, "ui.text.import.label", null, 1),
        Row("BTN_SERIALTXT_CULTURE_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_CULTURE", 3, TaktPermCodes.ActionCultureExport, 99, "ui.text.export.label", null, 1),
        Row("MENU_SERIALTXT_TRANSLATION", "本地化翻译", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeLocale, 2, TaktPermCodes.MenuTranslation, 100, "ui.text.translation.title", "Translation", 0),
        Row("BTN_SERIALTXT_TRANSLATION_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationReload, 101, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationQuery, 102, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationReset, 103, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_CREATE", "新建", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationCreate, 104, "ui.text.new.label", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_UPDATE", "编辑", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationUpdate, 105, "ui.text.edit.label", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationDelete, 106, "ui.text.delete.label", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_IMPORT", "导入", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationImport, 107, "ui.text.import.label", null, 1),
        Row("BTN_SERIALTXT_TRANSLATION_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_TRANSLATION", 3, TaktPermCodes.ActionTranslationExport, 108, "ui.text.export.label", null, 1),
        Row("DIR_SERIALTXT_LOG", "系统日志", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuLog, 110, "ui.text.systemlog.menu", "Log", 0),
        Row("MENU_SERIALTXT_LOG_LOGIN", "登录日志", TaktMenuTypes.Menu, "DIR_SERIALTXT_LOG", 2, TaktPermCodes.MenuLogLogin, 111, "ui.text.loginlog.title", "LoginLog", 0),
        Row("BTN_SERIALTXT_LOG_LOGIN_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginQuery, 112, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_LOG_LOGIN_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginReset, 113, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_LOG_LOGIN_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginReload, 114, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_LOG_LOGIN_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginExport, 115, "ui.text.export.label", null, 1),
        Row("BTN_SERIALTXT_LOG_LOGIN_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_LOGIN", 3, TaktPermCodes.ActionLogLoginDelete, 116, "ui.text.delete.label", null, 1),
        Row("MENU_SERIALTXT_LOG_OPER", "操作日志", TaktMenuTypes.Menu, "DIR_SERIALTXT_LOG", 2, TaktPermCodes.MenuLogOper, 116, "ui.text.operlog.title", "OperLog", 0),
        Row("BTN_SERIALTXT_LOG_OPER_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperQuery, 117, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_LOG_OPER_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperReset, 118, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_LOG_OPER_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperReload, 119, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_LOG_OPER_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperExport, 120, "ui.text.export.label", null, 1),
        Row("BTN_SERIALTXT_LOG_OPER_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_OPER", 3, TaktPermCodes.ActionLogOperDelete, 121, "ui.text.delete.label", null, 1),
        Row("MENU_SERIALTXT_LOG_FILE", "文件日志", TaktMenuTypes.Menu, "DIR_SERIALTXT_LOG", 2, TaktPermCodes.MenuLogFile, 121, "ui.text.filelog.title", "FileLog", 0),
        Row("BTN_SERIALTXT_LOG_FILE_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_FILE", 3, TaktPermCodes.ActionLogFileQuery, 122, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_LOG_FILE_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_FILE", 3, TaktPermCodes.ActionLogFileReset, 123, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_LOG_FILE_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_FILE", 3, TaktPermCodes.ActionLogFileReload, 124, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_LOG_FILE_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_FILE", 3, TaktPermCodes.ActionLogFileExport, 125, "ui.text.export.label", null, 1),
        Row("BTN_SERIALTXT_LOG_FILE_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_FILE", 3, TaktPermCodes.ActionLogFileDelete, 126, "ui.text.delete.label", null, 1),
        Row("MENU_SERIALTXT_LOG_RUN", "执行日志", TaktMenuTypes.Menu, "DIR_SERIALTXT_LOG", 2, TaktPermCodes.MenuLogRun, 126, "ui.text.runlog.title", "RunLog", 0),
        Row("BTN_SERIALTXT_LOG_RUN_QUERY", "查询", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunQuery, 127, "ui.text.query2.label", null, 1),
        Row("BTN_SERIALTXT_LOG_RUN_RESET", "重置", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunReset, 128, "ui.text.reset.label", null, 1),
        Row("BTN_SERIALTXT_LOG_RUN_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunReload, 129, "ui.text.refresh.label", null, 1),
        Row("BTN_SERIALTXT_LOG_RUN_EXPORT", "导出", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunExport, 130, "ui.text.export.label", null, 1),
        Row("BTN_SERIALTXT_LOG_RUN_DELETE", "删除", TaktMenuTypes.Button, "MENU_SERIALTXT_LOG_RUN", 3, TaktPermCodes.ActionLogRunDelete, 131, "ui.text.delete.label", null, 1),
        Row(TaktPermCodes.MenuCodeHelp, "系统帮助", TaktMenuTypes.Directory, null, 1, TaktPermCodes.MenuHelp, 135, "ui.text.help.menu", "Help", 0),
        Row("MENU_SERIALTXT_HELP_DOC", "文档", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpDoc, 131, "ui.text.viewdocumentation.menu", "HelpView", 0),
        Row("MENU_SERIALTXT_HELP_LICENSE", "许可", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpLicense, 132, "ui.text.viewlicense.menu", "HelpLicense", 0),
        Row("MENU_SERIALTXT_HELP_ABOUT", "关于序号数据", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuHelpAbout, 133, "ui.text.serialtxthelpabout.menu", "HelpAbout", 0),
        Row("MENU_SERIALTXT_SYSTEM", "系统信息", TaktMenuTypes.Menu, TaktPermCodes.MenuCodeHelp, 2, TaktPermCodes.MenuSystem, 134, "ui.text.systeminformation.menu", "System", 0),
        Row("BTN_SERIALTXT_SYSTEM_RELOAD", "刷新", TaktMenuTypes.Button, "MENU_SERIALTXT_SYSTEM", 3, TaktPermCodes.ActionSystemReload, 140, "ui.text.refresh.label", null, 1)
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

        var path = item.MenuPath!;
        var parentCode = path[..path.LastIndexOf('/')];
        return idByCode[parentCode];
    }
}
