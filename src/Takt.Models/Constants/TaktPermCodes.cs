// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktPermCodes.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：SerialTxt 权限编码与菜单编码。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// SerialTxt 权限编码。
/// </summary>
/// <remarks>
/// 权限标识全部小写，最少四段。
/// 目录：dir:serialtxt:{业务}:list。
/// 菜单：menu:serialtxt:{业务}:list。
/// 按钮：btn:serialtxt:{业务}:{动作}。
/// 菜单编码：目录 DIR_，菜单 MENU_，按钮 BTN_。
/// </remarks>
public static class TaktPermCodes
{
    /// <summary>
    /// 种子超级用户用户名。
    /// </summary>
    public const string UserAdmin = "admin";

    /// <summary>
    /// 种子普通用户名 100313。
    /// </summary>
    public const string UserEndUser100313 = "100313";

    /// <summary>
    /// 种子普通用户名 100315。
    /// </summary>
    public const string UserEndUser100315 = "100315";

    /// <summary>
    /// 种子终端用户。
    /// </summary>
    /// <remarks>
    /// 角色编码为 enduser，显示名称为终端用户。
    /// </remarks>
    public static readonly string[] EndUsers = [UserEndUser100313, UserEndUser100315];

    /// <summary>
    /// 种子来宾用户名。
    /// </summary>
    /// <remarks>
    /// 角色编码为 guest，显示名称为来宾用户。
    /// </remarks>
    public const string UserGuest = "guest";

    /// <summary>
    /// 顶级菜单父 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单如主页、系统设置的 ParentId 统一为 1。
    /// </remarks>
    public const long RootParentId = 1;

    /// <summary>
    /// 业务领域。
    /// </summary>
    public const string Domain = "serialtxt";

    /// <summary>
    /// 身份认证按钮权限前缀。
    /// </summary>
    /// <remarks>
    /// 值为 btn:serialtxt:perm:。
    /// </remarks>
    public const string BtnPermPrefix = "btn:serialtxt:perm:";

    /// <summary>
    /// 身份认证菜单编码。
    /// </summary>
    public const string MenuCodeIdentity = "DIR_SERIALTXT_IDENTITY";

    /// <summary>
    /// 系统帮助菜单编码。
    /// </summary>
    public const string MenuCodeHelp = "DIR_SERIALTXT_HELP";

    /// <summary>
    /// 主页菜单编码。
    /// </summary>
    public const string MenuCodeHome = "MENU_SERIALTXT_HOME";

    /// <summary>
    /// 主页。
    /// </summary>
    /// <remarks>
    /// 值为 menu:serialtxt:home:list。
    /// </remarks>
    public const string MenuHome = "menu:serialtxt:home:list";

    /// <summary>
    /// 系统设置。
    /// </summary>
    /// <remarks>
    /// 值为 dir:serialtxt:settings:list。
    /// 页面内 FTP 服务器、工作目录、系统参数、密码管理使用对应菜单权限。
    /// </remarks>
    public const string MenuSettings = "dir:serialtxt:settings:list";

    /// <summary>
    /// FTP服务器。
    /// </summary>
    public const string MenuFtp = "menu:serialtxt:ftp:list";

    /// <summary>
    /// 工作目录。
    /// </summary>
    public const string MenuDirs = "menu:serialtxt:dirs:list";

    /// <summary>
    /// 系统参数。
    /// </summary>
    /// <remarks>
    /// 值为 menu:serialtxt:params:list。
    /// </remarks>
    public const string MenuParams = "menu:serialtxt:params:list";

    /// <summary>
    /// 密码管理。
    /// </summary>
    /// <remarks>
    /// 值为 menu:serialtxt:passwords:list。
    /// </remarks>
    public const string MenuPasswords = "menu:serialtxt:passwords:list";

    /// <summary>
    /// 测试数据库连接。
    /// </summary>
    /// <remarks>
    /// 值为 btn:serialtxt:system:test。挂在系统参数菜单下。
    /// </remarks>
    public const string ActionSystemTest = "btn:serialtxt:system:test";

    /// <summary>
    /// 系统信息。
    /// </summary>
    /// <remarks>
    /// 值为 menu:serialtxt:system:list。
    /// 帮助选择器栏末尾的系统信息。
    /// </remarks>
    public const string MenuSystem = "menu:serialtxt:system:list";

    /// <summary>
    /// 系统日志。
    /// </summary>
    public const string MenuLog = "dir:serialtxt:log:list";

    /// <summary>
    /// 登录日志菜单。
    /// </summary>
    /// <remarks>
    /// 权限码：menu:serialtxt:loglogin:list。
    /// </remarks>
    public const string MenuLogLogin = "menu:serialtxt:loglogin:list";

    /// <summary>
    /// 操作日志。
    /// </summary>
    public const string MenuLogOper = "menu:serialtxt:logoper:list";

    /// <summary>
    /// 文件日志。
    /// </summary>
    public const string MenuLogFile = "menu:serialtxt:logfile:list";

    /// <summary>
    /// 执行日志。
    /// </summary>
    public const string MenuLogRun = "menu:serialtxt:logrun:list";

    /// <summary>
    /// 定时任务。
    /// </summary>
    public const string MenuSchedule = "menu:serialtxt:schedule:list";

    /// <summary>
    /// 序号报表。
    /// </summary>
    /// <remarks>
    /// 值为 menu:serialtxt:report:list。
    /// </remarks>
    public const string MenuReport = "menu:serialtxt:report:list";

    /// <summary>
    /// 身份认证。
    /// </summary>
    public const string MenuPerm = "dir:serialtxt:perm:list";

    /// <summary>
    /// 系统用户。
    /// </summary>
    public const string MenuUser = "menu:serialtxt:user:list";

    /// <summary>
    /// 系统菜单。
    /// </summary>
    public const string MenuCatalog = "menu:serialtxt:menu:list";

    /// <summary>
    /// 系统角色。
    /// </summary>
    public const string MenuRole = "menu:serialtxt:role:list";

    /// <summary>
    /// 用户角色。
    /// </summary>
    public const string MenuUserRole = "menu:serialtxt:userrole:list";

    /// <summary>
    /// 角色菜单。
    /// </summary>
    public const string MenuRoleMenu = "menu:serialtxt:rolemenu:list";

    /// <summary>
    /// 本地化菜单编码。
    /// </summary>
    public const string MenuCodeLocale = "DIR_SERIALTXT_LOCALE";

    /// <summary>
    /// 本地化。
    /// </summary>
    /// <remarks>
    /// 值为 dir:serialtxt:locale:list。
    /// 页面内本地化语言、本地化翻译使用对应菜单权限。
    /// </remarks>
    public const string MenuLocale = "dir:serialtxt:locale:list";

    /// <summary>
    /// 本地化语言。
    /// </summary>
    public const string MenuCulture = "menu:serialtxt:culture:list";

    /// <summary>
    /// 本地化翻译。
    /// </summary>
    public const string MenuTranslation = "menu:serialtxt:translation:list";

    /// <summary>
    /// 系统帮助。
    /// </summary>
    public const string MenuHelp = "dir:serialtxt:help:list";

    /// <summary>
    /// 文档。
    /// </summary>
    public const string MenuHelpDoc = "menu:serialtxt:helpdoc:list";

    /// <summary>
    /// 查看许可。
    /// </summary>
    public const string MenuHelpLicense = "menu:serialtxt:helplicense:list";

    /// <summary>
    /// 关于序号数据。
    /// </summary>
    public const string MenuHelpAbout = "menu:serialtxt:helpabout:list";

    /// <summary>
    /// 测试FTP。
    /// </summary>
    public const string ActionFtpTest = "btn:serialtxt:ftp:test";

    /// <summary>
    /// 切换工作目录。
    /// </summary>
    public const string ActionDirsSwitch = "btn:serialtxt:dirs:switch";

    /// <summary>
    /// 更新数据库密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:serialtxt:passwords:database。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsDatabase = "btn:serialtxt:passwords:database";

    /// <summary>
    /// 更新FTP密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:serialtxt:passwords:ftp。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsFtp = "btn:serialtxt:passwords:ftp";

    /// <summary>
    /// 更新邮件密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:serialtxt:passwords:mail。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsMail = "btn:serialtxt:passwords:mail";

    /// <summary>
    /// 启动或停止定时。
    /// </summary>
    public const string ActionScheduleToggle = "btn:serialtxt:schedule:toggle";

    /// <summary>
    /// 手工执行。
    /// </summary>
    public const string ActionScheduleRun = "btn:serialtxt:schedule:run";

    /// <summary>
    /// 手工压缩。
    /// </summary>
    public const string ActionScheduleCompress = "btn:serialtxt:schedule:compress";

    /// <summary>
    /// 查询执行日志。
    /// </summary>
    public const string ActionScheduleQuery = "btn:serialtxt:schedule:query";

    /// <summary>
    /// 内部下载。
    /// </summary>
    public const string ActionScheduleDownload = "btn:serialtxt:schedule:download";

    /// <summary>
    /// 上传 FTP。
    /// </summary>
    public const string ActionScheduleUpload = "btn:serialtxt:schedule:upload";

    /// <summary>
    /// 发送通知邮件。
    /// </summary>
    public const string ActionScheduleSend = "btn:serialtxt:schedule:send";

    /// <summary>
    /// 系统用户查询。
    /// </summary>
    public const string ActionUserQuery = "btn:serialtxt:user:query";

    /// <summary>
    /// 系统用户重置。
    /// </summary>
    public const string ActionUserReset = "btn:serialtxt:user:reset";

    /// <summary>
    /// 系统用户刷新。
    /// </summary>
    public const string ActionUserReload = "btn:serialtxt:user:reload";

    /// <summary>
    /// 系统用户新增。
    /// </summary>
    public const string ActionUserCreate = "btn:serialtxt:user:create";

    /// <summary>
    /// 系统用户更新。
    /// </summary>
    public const string ActionUserUpdate = "btn:serialtxt:user:update";

    /// <summary>
    /// 系统用户删除。
    /// </summary>
    public const string ActionUserDelete = "btn:serialtxt:user:delete";

    /// <summary>
    /// 系统用户导入。
    /// </summary>
    public const string ActionUserImport = "btn:serialtxt:user:import";

    /// <summary>
    /// 系统用户导出。
    /// </summary>
    public const string ActionUserExport = "btn:serialtxt:user:export";

    /// <summary>
    /// 系统菜单查询。
    /// </summary>
    public const string ActionMenuQuery = "btn:serialtxt:menu:query";

    /// <summary>
    /// 系统菜单重置。
    /// </summary>
    public const string ActionMenuReset = "btn:serialtxt:menu:reset";

    /// <summary>
    /// 系统菜单刷新。
    /// </summary>
    public const string ActionMenuReload = "btn:serialtxt:menu:reload";

    /// <summary>
    /// 系统菜单新增。
    /// </summary>
    public const string ActionMenuCreate = "btn:serialtxt:menu:create";

    /// <summary>
    /// 系统菜单更新。
    /// </summary>
    public const string ActionMenuUpdate = "btn:serialtxt:menu:update";

    /// <summary>
    /// 系统菜单删除。
    /// </summary>
    public const string ActionMenuDelete = "btn:serialtxt:menu:delete";

    /// <summary>
    /// 系统菜单导入。
    /// </summary>
    public const string ActionMenuImport = "btn:serialtxt:menu:import";

    /// <summary>
    /// 系统菜单导出。
    /// </summary>
    public const string ActionMenuExport = "btn:serialtxt:menu:export";

    /// <summary>
    /// 系统角色查询。
    /// </summary>
    public const string ActionRoleQuery = "btn:serialtxt:role:query";

    /// <summary>
    /// 系统角色重置。
    /// </summary>
    public const string ActionRoleReset = "btn:serialtxt:role:reset";

    /// <summary>
    /// 系统角色刷新。
    /// </summary>
    public const string ActionRoleReload = "btn:serialtxt:role:reload";

    /// <summary>
    /// 系统角色新增。
    /// </summary>
    public const string ActionRoleCreate = "btn:serialtxt:role:create";

    /// <summary>
    /// 系统角色更新。
    /// </summary>
    public const string ActionRoleUpdate = "btn:serialtxt:role:update";

    /// <summary>
    /// 系统角色删除。
    /// </summary>
    public const string ActionRoleDelete = "btn:serialtxt:role:delete";

    /// <summary>
    /// 系统角色导入。
    /// </summary>
    public const string ActionRoleImport = "btn:serialtxt:role:import";

    /// <summary>
    /// 系统角色导出。
    /// </summary>
    public const string ActionRoleExport = "btn:serialtxt:role:export";

    /// <summary>
    /// 用户角色查询。
    /// </summary>
    public const string ActionUserRoleQuery = "btn:serialtxt:userrole:query";

    /// <summary>
    /// 用户角色重置。
    /// </summary>
    public const string ActionUserRoleReset = "btn:serialtxt:userrole:reset";

    /// <summary>
    /// 用户角色刷新。
    /// </summary>
    public const string ActionUserRoleReload = "btn:serialtxt:userrole:reload";

    /// <summary>
    /// 用户角色新增。
    /// </summary>
    public const string ActionUserRoleCreate = "btn:serialtxt:userrole:create";

    /// <summary>
    /// 用户角色更新。
    /// </summary>
    public const string ActionUserRoleUpdate = "btn:serialtxt:userrole:update";

    /// <summary>
    /// 用户角色删除。
    /// </summary>
    public const string ActionUserRoleDelete = "btn:serialtxt:userrole:delete";

    /// <summary>
    /// 用户角色导入。
    /// </summary>
    public const string ActionUserRoleImport = "btn:serialtxt:userrole:import";

    /// <summary>
    /// 用户角色导出。
    /// </summary>
    public const string ActionUserRoleExport = "btn:serialtxt:userrole:export";

    /// <summary>
    /// 用户角色分配。
    /// </summary>
    public const string ActionUserRoleAssign = "btn:serialtxt:userrole:assign";

    /// <summary>
    /// 角色菜单查询。
    /// </summary>
    public const string ActionRoleMenuQuery = "btn:serialtxt:rolemenu:query";

    /// <summary>
    /// 角色菜单重置。
    /// </summary>
    public const string ActionRoleMenuReset = "btn:serialtxt:rolemenu:reset";

    /// <summary>
    /// 角色菜单刷新。
    /// </summary>
    public const string ActionRoleMenuReload = "btn:serialtxt:rolemenu:reload";

    /// <summary>
    /// 角色菜单新增。
    /// </summary>
    public const string ActionRoleMenuCreate = "btn:serialtxt:rolemenu:create";

    /// <summary>
    /// 角色菜单更新。
    /// </summary>
    public const string ActionRoleMenuUpdate = "btn:serialtxt:rolemenu:update";

    /// <summary>
    /// 角色菜单删除。
    /// </summary>
    public const string ActionRoleMenuDelete = "btn:serialtxt:rolemenu:delete";

    /// <summary>
    /// 角色菜单导入。
    /// </summary>
    public const string ActionRoleMenuImport = "btn:serialtxt:rolemenu:import";

    /// <summary>
    /// 角色菜单导出。
    /// </summary>
    public const string ActionRoleMenuExport = "btn:serialtxt:rolemenu:export";

    /// <summary>
    /// 角色菜单授权。
    /// </summary>
    public const string ActionRoleMenuGrant = "btn:serialtxt:rolemenu:grant";

    /// <summary>
    /// 本地化语言查询。
    /// </summary>
    public const string ActionCultureQuery = "btn:serialtxt:culture:query";

    /// <summary>
    /// 本地化语言刷新。
    /// </summary>
    public const string ActionCultureReload = "btn:serialtxt:culture:reload";

    /// <summary>
    /// 本地化语言新增。
    /// </summary>
    public const string ActionCultureCreate = "btn:serialtxt:culture:create";

    /// <summary>
    /// 本地化语言更新。
    /// </summary>
    public const string ActionCultureUpdate = "btn:serialtxt:culture:update";

    /// <summary>
    /// 本地化语言删除。
    /// </summary>
    public const string ActionCultureDelete = "btn:serialtxt:culture:delete";

    /// <summary>
    /// 本地化语言导入。
    /// </summary>
    public const string ActionCultureImport = "btn:serialtxt:culture:import";

    /// <summary>
    /// 本地化语言导出。
    /// </summary>
    public const string ActionCultureExport = "btn:serialtxt:culture:export";

    /// <summary>
    /// 本地化翻译查询。
    /// </summary>
    public const string ActionTranslationQuery = "btn:serialtxt:translation:query";

    /// <summary>
    /// 本地化翻译刷新。
    /// </summary>
    public const string ActionTranslationReload = "btn:serialtxt:translation:reload";

    /// <summary>
    /// 本地化翻译新增。
    /// </summary>
    public const string ActionTranslationCreate = "btn:serialtxt:translation:create";

    /// <summary>
    /// 本地化翻译更新。
    /// </summary>
    public const string ActionTranslationUpdate = "btn:serialtxt:translation:update";

    /// <summary>
    /// 本地化翻译删除。
    /// </summary>
    public const string ActionTranslationDelete = "btn:serialtxt:translation:delete";

    /// <summary>
    /// 本地化翻译导入。
    /// </summary>
    public const string ActionTranslationImport = "btn:serialtxt:translation:import";

    /// <summary>
    /// 本地化翻译导出。
    /// </summary>
    public const string ActionTranslationExport = "btn:serialtxt:translation:export";

    /// <summary>
    /// 查询登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:serialtxt:loglogin:query。
    /// </remarks>
    public const string ActionLogLoginQuery = "btn:serialtxt:loglogin:query";

    /// <summary>
    /// 重置登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:serialtxt:loglogin:reset。
    /// </remarks>
    public const string ActionLogLoginReset = "btn:serialtxt:loglogin:reset";

    /// <summary>
    /// 刷新登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:serialtxt:loglogin:reload。
    /// </remarks>
    public const string ActionLogLoginReload = "btn:serialtxt:loglogin:reload";

    /// <summary>
    /// 导出登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:serialtxt:loglogin:export。
    /// </remarks>
    public const string ActionLogLoginExport = "btn:serialtxt:loglogin:export";

    /// <summary>
    /// 删除登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:serialtxt:loglogin:delete。
    /// </remarks>
    public const string ActionLogLoginDelete = "btn:serialtxt:loglogin:delete";

    /// <summary>
    /// 操作日志查询。
    /// </summary>
    public const string ActionLogOperQuery = "btn:serialtxt:logoper:query";

    /// <summary>
    /// 操作日志重置。
    /// </summary>
    public const string ActionLogOperReset = "btn:serialtxt:logoper:reset";

    /// <summary>
    /// 操作日志刷新。
    /// </summary>
    public const string ActionLogOperReload = "btn:serialtxt:logoper:reload";

    /// <summary>
    /// 操作日志导出。
    /// </summary>
    public const string ActionLogOperExport = "btn:serialtxt:logoper:export";

    /// <summary>
    /// 删除操作日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:serialtxt:logoper:delete。
    /// </remarks>
    public const string ActionLogOperDelete = "btn:serialtxt:logoper:delete";

    /// <summary>
    /// 文件日志查询。
    /// </summary>
    public const string ActionLogFileQuery = "btn:serialtxt:logfile:query";

    /// <summary>
    /// 文件日志重置。
    /// </summary>
    public const string ActionLogFileReset = "btn:serialtxt:logfile:reset";

    /// <summary>
    /// 文件日志刷新。
    /// </summary>
    public const string ActionLogFileReload = "btn:serialtxt:logfile:reload";

    /// <summary>
    /// 文件日志导出。
    /// </summary>
    public const string ActionLogFileExport = "btn:serialtxt:logfile:export";

    /// <summary>
    /// 删除文件日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:serialtxt:logfile:delete。
    /// </remarks>
    public const string ActionLogFileDelete = "btn:serialtxt:logfile:delete";

    /// <summary>
    /// 执行日志查询。
    /// </summary>
    public const string ActionLogRunQuery = "btn:serialtxt:logrun:query";

    /// <summary>
    /// 执行日志重置。
    /// </summary>
    public const string ActionLogRunReset = "btn:serialtxt:logrun:reset";

    /// <summary>
    /// 执行日志刷新。
    /// </summary>
    public const string ActionLogRunReload = "btn:serialtxt:logrun:reload";

    /// <summary>
    /// 执行日志导出。
    /// </summary>
    public const string ActionLogRunExport = "btn:serialtxt:logrun:export";

    /// <summary>
    /// 删除执行日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:serialtxt:logrun:delete。
    /// </remarks>
    public const string ActionLogRunDelete = "btn:serialtxt:logrun:delete";

    /// <summary>
    /// 重置执行日志查询。
    /// </summary>
    public const string ActionScheduleReset = "btn:serialtxt:schedule:reset";

    /// <summary>
    /// 刷新执行日志。
    /// </summary>
    public const string ActionScheduleReload = "btn:serialtxt:schedule:reload";

    /// <summary>
    /// 查询序号报表。
    /// </summary>
    public const string ActionReportQuery = "btn:serialtxt:report:query";

    /// <summary>
    /// 重置序号报表查询。
    /// </summary>
    public const string ActionReportReset = "btn:serialtxt:report:reset";

    /// <summary>
    /// 刷新序号报表。
    /// </summary>
    public const string ActionReportReload = "btn:serialtxt:report:reload";

    /// <summary>
    /// 下载序号报表。
    /// </summary>
    public const string ActionReportDownload = "btn:serialtxt:report:download";

    /// <summary>
    /// 本地化语言重置。
    /// </summary>
    public const string ActionCultureReset = "btn:serialtxt:culture:reset";

    /// <summary>
    /// 本地化翻译重置。
    /// </summary>
    public const string ActionTranslationReset = "btn:serialtxt:translation:reset";

    /// <summary>
    /// 系统信息刷新。
    /// </summary>
    public const string ActionSystemReload = "btn:serialtxt:system:reload";

    /// <summary>
    /// 菜单 Tag 对应权限编码。
    /// </summary>
    /// <param name="tag">
    /// 导航 Tag。
    /// </param>
    /// <returns>
    /// 权限编码；无对应菜单时为 null。
    /// </returns>
    public static string? MenuCodeForTag(string tag) => tag switch
    {
        "Home" => MenuHome,
        "Settings" => MenuSettings,
        "Ftp" => MenuFtp,
        "Dirs" => MenuDirs,
        "System" => MenuSystem,
        "Log" => MenuLog,
        "LoginLog" => MenuLogLogin,
        "OperLog" => MenuLogOper,
        "FileLog" => MenuLogFile,
        "RunLog" => MenuLogRun,
        "Schedule" => MenuSchedule,
        "Report" => MenuReport,
        "Perm" => MenuPerm,
        "User" => MenuUser,
        "Menu" => MenuCatalog,
        "Role" => MenuRole,
        "UserRole" => MenuUserRole,
        "RoleMenu" => MenuRoleMenu,
        "Culture" => MenuLocale,
        "Translation" => MenuTranslation,
        "Help" => MenuHelp,
        "HelpView" => MenuHelpDoc,
        "HelpLicense" => MenuHelpLicense,
        "HelpAbout" => MenuHelpAbout,
        "HelpSystem" => MenuSystem,
        "Params" => MenuParams,
        "Passwords" => MenuPasswords,
        _ => null
    };
}
