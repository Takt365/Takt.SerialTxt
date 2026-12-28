// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtMenuService.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：按用户、角色、权限、角色用户、角色菜单五表做权限校验与维护。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using SqlSugar;
using System.Data;
using System.Linq.Expressions;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Common;
using Takt.Models.Options;
using Takt.Models.Repositories;
using Takt.Models.Security;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 权限服务。
/// </summary>
/// <remarks>
/// 登录用户必须是用户表中已是否启用的应用用户。
/// 角色用户来自角色用户表，权限来自该用户全部角色的角色菜单表。
/// 匹配顺序：拒绝优先，再允许；支持 *、前缀、精确。
/// 帮助菜单始终允许。
/// </remarks>
public sealed class TaktSerialTxtMenuService : ITaktSerialTxtMenuService
{
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private readonly ITaktRbacService _rbac;
    private readonly Dictionary<Type, object> _repositories = new();

    /// <summary>
    /// 构造权限服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="userRepository">
    /// 用户仓储。
    /// </param>
    /// <param name="roleRepository">
    /// 角色仓储。
    /// </param>
    /// <param name="userRoleRepository">
    /// 角色用户仓储。
    /// </param>
    /// <param name="rolePermRepository">
    /// 角色菜单仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置，含 Database:DbType。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <param name="rbac">
    /// 通用 RBAC 鉴权服务。
    /// </param>
    public TaktSerialTxtMenuService(
        ITaktRepository<TaktSerialTxtMenu> repository,
        ITaktRepository<TaktSerialTxtUser> userRepository,
        ITaktRepository<TaktSerialTxtRole> roleRepository,
        ITaktRepository<TaktSerialTxtUserRole> userRoleRepository,
        ITaktRepository<TaktSerialTxtRoleMenu> rolePermRepository,
        TaktDbOptions dbOptions,
        ITaktDbContext dbContext,
        ITaktRbacService rbac)
    {
        _serialTxtPermRepository = repository ?? throw new ArgumentNullException(nameof(repository));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _rbac = rbac ?? throw new ArgumentNullException(nameof(rbac));
        _repositories[typeof(TaktSerialTxtMenu)] = _serialTxtPermRepository;
        _repositories[typeof(TaktSerialTxtUser)] = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _repositories[typeof(TaktSerialTxtRole)] = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _repositories[typeof(TaktSerialTxtUserRole)] = userRoleRepository ?? throw new ArgumentNullException(nameof(userRoleRepository));
        _repositories[typeof(TaktSerialTxtRoleMenu)] = rolePermRepository ?? throw new ArgumentNullException(nameof(rolePermRepository));
    }

    /// <summary>
    /// 当前应用用户名。
    /// </summary>
    private string CurrentUser => _rbac.CurrentUser;

    /// <summary>
    /// 用角色表填充角色用户名称。
    /// </summary>
    /// <param name="rows">
    /// 角色用户行。
    /// </param>
    /// <returns>
    /// 已填充角色名称的行。
    /// </returns>
    internal List<TaktSerialTxtUserRole> FillRoleNames(List<TaktSerialTxtUserRole> rows)
    {
        FillUserRoleNames(_dbContext, rows);
        return rows;
    }

    /// <summary>
    /// 用角色表填充角色菜单名称。
    /// </summary>
    /// <param name="rows">
    /// 角色菜单行。
    /// </param>
    /// <returns>
    /// 已填充角色名称的行。
    /// </returns>
    internal List<TaktSerialTxtRoleMenu> FillRoleNames(List<TaktSerialTxtRoleMenu> rows)
    {
        FillGrantRoleNames(_dbContext, rows);
        return rows;
    }
    /// <summary>
    /// 写入或更新一条角色菜单。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="menuCode">
    /// 菜单编码。
    /// </param>
    /// <param name="granted">
    /// true=允许，false=拒绝。
    /// </param>
    /// <remarks>
    /// RoleCode 与 MenuCode 联合唯一。已软删除的同行会恢复，并清空 DeletedBy、DeletedAt。
    /// IsDeleted：0=未删除，1=已删除。
    /// </remarks>
    internal void SaveGrant(string roleCode, string menuCode, bool granted)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionRoleMenuGrant, out var deny))
            throw new InvalidOperationException(deny);

        roleCode = roleCode.Trim();
        menuCode = (menuCode ?? string.Empty).Trim();
        if (roleCode.Length == 0 || menuCode.Length == 0)
            throw new InvalidOperationException("ui.text.rolecodeandpermissioncodecannotbeempty.required");
        if (!TaktRegexHelper.IsRoleCode(roleCode))
            throw new InvalidOperationException("ui.text.rolecode.invalid");
        if (!TaktRegexHelper.IsMenuCode(menuCode))
            throw new InvalidOperationException("ui.text.menucode.invalid");

        var db = _dbContext;
        db.EnsureLogTables();
        RequireEnabledRole(db, roleCode);
        var existing = LoadRows<TaktSerialTxtRoleMenu>(x => x.RoleCode == roleCode && x.MenuCode == menuCode)
            .OrderBy(x => x.IsDeleted)
            .FirstOrDefault();
        if (existing is null)
        {
            InsertRow(new TaktSerialTxtRoleMenu
            {
                RoleCode = roleCode,
                MenuCode = menuCode,
                IsGranted = granted ? 1 : 0,
                CreatedBy = TaktActor.Stamp(CurrentUser)
            });
        }
        else
        {
            existing.IsGranted = granted ? 1 : 0;
            existing.IsDeleted = 0;
            existing.DeletedBy = null;
            existing.DeletedAt = null;
            existing.UpdatedBy = TaktActor.Stamp(CurrentUser);
            existing.UpdatedAt = DateTime.Now;
            UpdateRow(existing);
        }

        if (_rbac.HasRole(roleCode))
            _rbac.Reload();
    }

    /// <summary>
    /// 为用户分配角色。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <remarks>
    /// 原分配方式是每个用户一个角色，保存后替换该用户的角色用户关联。
    /// admin 必须保持 super，避免锁定超级权限。
    /// </remarks>
    internal void SaveUserRole(string userName, string roleCode)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionUserRoleAssign, out var deny))
            throw new InvalidOperationException(deny);

        userName = userName.Trim();
        roleCode = roleCode.Trim();
        if (userName.Length == 0 || roleCode.Length == 0)
            throw new InvalidOperationException("ui.text.usernameandrolecodecannotbeempty.required");
        if (!TaktRegexHelper.IsUserName(userName))
            throw new InvalidOperationException("ui.text.username.invalid");
        if (!TaktRegexHelper.IsRoleCode(roleCode))
            throw new InvalidOperationException("ui.text.rolecode.invalid");
        if (string.Equals(userName, TaktPermCodes.UserAdmin, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(roleCode, TaktUserRoles.Super, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("ui.text.adminmustmaintainthesuperuserrole.message");

        var db = _dbContext;
        db.EnsureLogTables();
        RequireEnabledUser(db, userName);
        RequireEnabledRole(db, roleCode);
        ReplaceUserRole(db, userName, roleCode, CurrentUser);

        if (string.Equals(userName, CurrentUser, StringComparison.OrdinalIgnoreCase))
            _rbac.Reload();
    }

    /// <summary>
    /// 按穿梭框结果替换用户的角色集合。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="roleCodes">
    /// 已选中角色编码。
    /// </param>
    /// <remarks>
    /// 至少选择一个角色。admin 必须保持 super。
    /// 未选中的原角色关联软删除。
    /// </remarks>
    internal void SaveUserRoles(string userName, IReadOnlyList<string> roleCodes)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionUserRoleAssign, out var deny))
            throw new InvalidOperationException(deny);

        userName = (userName ?? string.Empty).Trim();
        var codes = NormalizeKeys(roleCodes);
        if (userName.Length == 0)
            throw new InvalidOperationException("ui.text.usernamecannotbeempty.required");
        if (!TaktRegexHelper.IsUserName(userName))
            throw new InvalidOperationException("ui.text.username.invalid");
        if (codes.Count == 0)
            throw new InvalidOperationException("ui.text.selectatleastonerole.message");
        if (string.Equals(userName, TaktPermCodes.UserAdmin, StringComparison.OrdinalIgnoreCase)
            && !codes.Any(x => string.Equals(x, TaktUserRoles.Super, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("ui.text.adminmustmaintainthesuperuserrole.message");

        var db = _dbContext;
        db.EnsureLogTables();
        RequireEnabledUser(db, userName);
        foreach (var code in codes)
            RequireEnabledRole(db, code);
        ReplaceUserRoles(db, userName, codes, CurrentUser);

        if (string.Equals(userName, CurrentUser, StringComparison.OrdinalIgnoreCase))
            _rbac.Reload();
    }

    /// <summary>
    /// 按穿梭框结果替换角色的用户集合。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="userNames">
    /// 已选中用户名。
    /// </param>
    /// <remarks>
    /// 只改该角色的用户关联。admin 不能移出 super。
    /// 用户被移出后若已无角色，补终端角色用户。
    /// </remarks>
    internal void SaveRoleUsers(string roleCode, IReadOnlyList<string> userNames)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionUserRoleAssign, out var deny))
            throw new InvalidOperationException(deny);

        roleCode = (roleCode ?? string.Empty).Trim();
        var names = NormalizeKeys(userNames);
        if (roleCode.Length == 0)
            throw new InvalidOperationException("ui.text.rolecodecannotbeempty.required");
        if (!TaktRegexHelper.IsRoleCode(roleCode))
            throw new InvalidOperationException("ui.text.rolecode.invalid");
        if (string.Equals(roleCode, TaktUserRoles.Super, StringComparison.OrdinalIgnoreCase)
            && !names.Any(x => string.Equals(x, TaktPermCodes.UserAdmin, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("ui.text.adminmustmaintainthesuperuserrole.message");

        var db = _dbContext;
        db.EnsureLogTables();
        RequireEnabledRole(db, roleCode);
        foreach (var name in names)
            RequireEnabledUser(db, name);

        var current = LoadRows<TaktSerialTxtUserRole>(x => x.IsDeleted == 0 && x.RoleCode == roleCode);
        var selected = names.ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
            EnsureUserRole(db, name, roleCode, CurrentUser);

        var removed = new List<string>();
        foreach (var row in current)
        {
            if (selected.Contains(row.UserCode))
                continue;
            if (string.Equals(row.UserCode, TaktPermCodes.UserAdmin, StringComparison.OrdinalIgnoreCase)
                && string.Equals(row.RoleCode, TaktUserRoles.Super, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("ui.text.adminmustmaintainthesuperuserrole.message");

            row.IsDeleted = 1;
            row.DeletedBy = TaktActor.Stamp(CurrentUser);
            row.DeletedAt = DateTime.Now;
            row.UpdatedBy = TaktActor.Stamp(CurrentUser);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
            removed.Add(row.UserCode);
        }

        foreach (var name in removed.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var left = LoadRows<TaktSerialTxtUserRole>(x => x.IsDeleted == 0 && x.UserCode == name);
            if (left.Count == 0)
                EnsureUserRole(db, name, TaktUserRoles.EndUser, CurrentUser);
        }

        if (current.Any(x => string.Equals(x.UserCode, CurrentUser, StringComparison.OrdinalIgnoreCase))
            || names.Any(x => string.Equals(x, CurrentUser, StringComparison.OrdinalIgnoreCase)))
            _rbac.Reload();
    }

    /// <summary>
    /// 按穿梭框结果替换角色的权限集合。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="menuCodes">
    /// 已选中菜单编码。
    /// </param>
    /// <remarks>
    /// 已选中写入允许。原先存在但未选中的角色菜单软删除。
    /// IsGranted：1=允许。
    /// </remarks>
    internal void SaveRoleGrants(string roleCode, IReadOnlyList<string> menuCodes)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionRoleMenuGrant, out var deny))
            throw new InvalidOperationException(deny);

        roleCode = (roleCode ?? string.Empty).Trim();
        var codes = NormalizeKeys(menuCodes).Select(x => (x ?? string.Empty).Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (roleCode.Length == 0)
            throw new InvalidOperationException("ui.text.rolecodecannotbeempty.required");
        if (!TaktRegexHelper.IsRoleCode(roleCode))
            throw new InvalidOperationException("ui.text.rolecode.invalid");
        foreach (var menuCode in codes)
        {
            if (!TaktRegexHelper.IsMenuCode(menuCode))
                throw new InvalidOperationException("ui.text.menucode.invalid");
        }

        var db = _dbContext;
        db.EnsureLogTables();
        RequireEnabledRole(db, roleCode);
        var selected = codes.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var existing = LoadRows<TaktSerialTxtRoleMenu>(x => x.RoleCode == roleCode);
        foreach (var menuCode in codes)
        {
            var row = existing
                .Where(x => string.Equals(x.MenuCode, menuCode, StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x.IsDeleted)
                .FirstOrDefault();
            if (row is null)
            {
                InsertRow(new TaktSerialTxtRoleMenu
                {
                    RoleCode = roleCode,
                    MenuCode = menuCode,
                    IsGranted = 1,
                    CreatedBy = TaktActor.Stamp(CurrentUser)
                });
                continue;
            }

            row.IsGranted = 1;
            row.IsDeleted = 0;
            row.DeletedBy = null;
            row.DeletedAt = null;
            row.UpdatedBy = TaktActor.Stamp(CurrentUser);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
        }

        foreach (var row in existing.Where(x => x.IsDeleted == 0 && !selected.Contains(x.MenuCode)))
        {
            row.IsDeleted = 1;
            row.DeletedBy = TaktActor.Stamp(CurrentUser);
            row.DeletedAt = DateTime.Now;
            row.UpdatedBy = TaktActor.Stamp(CurrentUser);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
        }

        ReloadIfCurrentRole(roleCode);
    }

    /// <summary>
    /// 新增用户。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="userName">
    /// 显示名称。
    /// </param>
    /// <param name="userType">
    /// 用户类型字典：超级用户、来宾用户、终端用户。也可传入 super、guest、enduser。
    /// </param>
    /// <param name="avatar">
    /// 头像。空字符串表示默认图标。也可传入本地 svg、gif、png、jpg 路径。
    /// </param>
    /// <param name="isEnabled">
    /// 1=是否启用，0=停用。
    /// </param>
    /// <remarks>
    /// 已软删除的同名用户会恢复并覆盖显示名称、类型、头像与是否启用状态。
    /// 头像文件复制到仓库后写入相对路径。空值清除已保存头像。
    /// IsBuiltin：新增行为 0。
    /// </remarks>
    internal void CreateUser(string userCode, string userName, string nickName, string email, string userType, string avatar, int isEnabled)
    {
        Demand(TaktPermCodes.ActionUserCreate);
        userCode = (userCode ?? string.Empty).Trim();
        userName = (userName ?? string.Empty).Trim();
        nickName = (nickName ?? string.Empty).Trim();
        email = (email ?? string.Empty).Trim();
        userType = NormalizeUserType(userType);
        avatar = (avatar ?? string.Empty).Trim();
        if (userCode.Length == 0)
            throw new InvalidOperationException("ui.text.usernamecannotbeempty.required");
        if (!TaktRegexHelper.IsUserName(userCode))
            throw new InvalidOperationException("ui.text.username.invalid");
        if (userName.Length == 0)
            throw new InvalidOperationException("ui.text.displaynamecannotbeempty.required");
        if (!TaktRegexHelper.IsDisplayName(userName))
            throw new InvalidOperationException("ui.text.displayname.invalid");
        if (nickName.Length == 0)
            throw new InvalidOperationException("ui.text.nicknamecannotbeempty.required");
        if (!TaktRegexHelper.IsNickName(nickName))
            throw new InvalidOperationException("ui.text.nickname.invalid");
        if (email.Length == 0)
            throw new InvalidOperationException("ui.text.emailcannotbeempty.required");
        if (!TaktRegexHelper.IsEmail(email))
            throw new InvalidOperationException("ui.text.email.invalid");
        isEnabled = isEnabled == 0 ? 0 : 1;
        if (string.Equals(userCode, TaktPermCodes.UserAdmin, StringComparison.OrdinalIgnoreCase) && isEnabled == 0)
            throw new InvalidOperationException("ui.text.admincannotbedisabled.message");
        avatar = TaktAvatar.NormalizeAndStore(userName, avatar);

        var db = _dbContext;
        db.EnsureLogTables();
        var existing = LoadRows<TaktSerialTxtUser>(x => x.UserCode == userName)
            .FirstOrDefault();
        if (existing is not null && existing.IsDeleted == 0)
            throw new InvalidOperationException("ui.text.useralreadyexists.message" + userCode);
        if (existing is not null)
        {
            existing.UserName = userName;
            existing.NickName = nickName;
            existing.Email = email;
            existing.UserType = userType;
            existing.Avatar = avatar;
            existing.IsEnabled = isEnabled;
            existing.SortOrder = NextSort<TaktSerialTxtUser>();
            existing.IsDeleted = 0;
            existing.DeletedBy = null;
            existing.DeletedAt = null;
            existing.UpdatedBy = TaktActor.Stamp(CurrentUser);
            existing.UpdatedAt = DateTime.Now;
            UpdateRow(existing);
            return;
        }

        InsertRow(new TaktSerialTxtUser
        {
            UserCode = userCode,
            UserName = userName,
            NickName = nickName,
            Email = email,
            UserType = userType,
            PasswordHash = string.Empty,
            Avatar = avatar,
            IsBuiltin = 0,
            IsEnabled = isEnabled,
            SortOrder = NextSort<TaktSerialTxtUser>(),
            CreatedBy = TaktActor.Stamp(CurrentUser)
        });
    }

    /// <summary>
    /// 更新用户显示名称、类型、头像与是否启用状态。
    /// </summary>
    /// <param name="id">
    /// 用户主键。
    /// </param>
    /// <param name="userName">
    /// 显示名称。
    /// </param>
    /// <param name="userType">
    /// 用户类型字典：超级用户、来宾用户、终端用户。也可传入 super、guest、enduser。
    /// </param>
    /// <param name="avatar">
    /// 头像。空字符串表示默认图标。也可传入本地 svg、gif、png、jpg 路径。
    /// </param>
    /// <param name="isEnabled">
    /// 1=是否启用，0=停用。
    /// </param>
    /// <remarks>
    /// 头像文件复制到仓库后写入相对路径。空值清除已保存头像。
    /// </remarks>
    internal void SaveUser(long id, string userName, string nickName, string email, string userType, string avatar, int isEnabled)
    {
        Demand(TaktPermCodes.ActionUserUpdate);
        userName = (userName ?? string.Empty).Trim();
        nickName = (nickName ?? string.Empty).Trim();
        email = (email ?? string.Empty).Trim();
        userType = NormalizeUserType(userType);
        avatar = (avatar ?? string.Empty).Trim();
        if (userName.Length == 0)
            throw new InvalidOperationException("ui.text.displaynamecannotbeempty.required");
        if (!TaktRegexHelper.IsDisplayName(userName))
            throw new InvalidOperationException("ui.text.displayname.invalid");
        if (nickName.Length == 0)
            throw new InvalidOperationException("ui.text.nicknamecannotbeempty.required");
        if (!TaktRegexHelper.IsNickName(nickName))
            throw new InvalidOperationException("ui.text.nickname.invalid");
        if (email.Length == 0)
            throw new InvalidOperationException("ui.text.emailcannotbeempty.required");
        if (!TaktRegexHelper.IsEmail(email))
            throw new InvalidOperationException("ui.text.email.invalid");
        isEnabled = isEnabled == 0 ? 0 : 1;

        var db = _dbContext;
        db.EnsureLogTables();
        var user = LoadRows<TaktSerialTxtUser>(x => x.IsDeleted == 0 && x.Id == id)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.userdoesnotexist.message");
        if (string.Equals(user.UserCode, TaktPermCodes.UserAdmin, StringComparison.OrdinalIgnoreCase) && isEnabled == 0)
            throw new InvalidOperationException("ui.text.admincannotbedisabled.message");

        avatar = TaktAvatar.NormalizeAndStore(user.UserCode, avatar);
        user.UserName = userName;
        user.NickName = nickName;
        user.Email = email;
        user.UserType = userType;
        user.Avatar = avatar;
        user.IsEnabled = isEnabled;
        user.SortOrder = KeepOrNextSort<TaktSerialTxtUser>(user.SortOrder);
        user.UpdatedBy = TaktActor.Stamp(CurrentUser);
        user.UpdatedAt = DateTime.Now;
        UpdateRow(user);
        if (string.Equals(user.UserCode, CurrentUser, StringComparison.OrdinalIgnoreCase))
            _rbac.Reload();
    }

    /// <summary>
    /// 软删除用户及其角色用户关联。
    /// </summary>
    /// <param name="id">
    /// 用户主键。
    /// </param>
    /// <remarks>
    /// admin 与当前登录用户不能删除。
    /// IsDeleted：0=未删除，1=已删除。
    /// </remarks>
    internal void DeleteUser(long id)
    {
        Demand(TaktPermCodes.ActionUserDelete);
        var db = _dbContext;
        db.EnsureLogTables();
        var user = LoadRows<TaktSerialTxtUser>(x => x.IsDeleted == 0 && x.Id == id)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.userdoesnotexist.message");
        if (string.Equals(user.UserCode, TaktPermCodes.UserAdmin, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("ui.text.admincannotbedeleted.message");
        if (string.Equals(user.UserCode, CurrentUser, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("ui.text.thecurrentlyloggedinusercannotbedeleted.message");

        user.IsDeleted = 1;
        user.DeletedBy = TaktActor.Stamp(CurrentUser);
        user.DeletedAt = DateTime.Now;
        user.UpdatedBy = TaktActor.Stamp(CurrentUser);
        user.UpdatedAt = DateTime.Now;
        UpdateRow(user);
        SoftDeleteUserRoles(db, user.UserCode);
        TaktAvatar.DeleteFiles(user.UserCode);
    }

    /// <summary>
    /// 新增角色。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="roleName">
    /// 角色名称。
    /// </param>
    /// <param name="isEnabled">
    /// 1=是否启用，0=停用。
    /// </param>
    /// <remarks>
    /// 已软删除的同一编码角色会恢复并覆盖名称与是否启用状态。
    /// 内置角色编码不允许再次新增。
    /// IsBuiltin：新增行为 0。
    /// </remarks>
    internal void CreateRole(string roleCode, string roleName, int isEnabled)
    {
        Demand(TaktPermCodes.ActionRoleCreate);
        roleCode = (roleCode ?? string.Empty).Trim();
        roleName = (roleName ?? string.Empty).Trim();
        if (roleCode.Length == 0)
            throw new InvalidOperationException("ui.text.rolecodecannotbeempty.required");
        if (!TaktRegexHelper.IsRoleCode(roleCode))
            throw new InvalidOperationException("ui.text.rolecode.invalid");
        if (roleCode.Length > 20)
            throw new InvalidOperationException("ui.text.thecharactercodelengthcannotexceed.message");
        if (roleName.Length == 0)
            throw new InvalidOperationException("ui.text.rolenamecannotbeempty.required");
        if (!TaktRegexHelper.IsRoleName(roleName))
            throw new InvalidOperationException("ui.text.rolename.invalid");
        isEnabled = isEnabled == 0 ? 0 : 1;
        if (TaktUserRoles.IsKnown(roleCode))
            throw new InvalidOperationException("ui.text.builtinrolescannotbeadded.message" + roleCode);
        if (string.Equals(roleCode, TaktUserRoles.Super, StringComparison.OrdinalIgnoreCase) && isEnabled == 0)
            throw new InvalidOperationException("ui.text.thesuperuserrolecannotbedeactivated.message");

        var db = _dbContext;
        db.EnsureLogTables();
        var existing = LoadRows<TaktSerialTxtRole>(x => x.RoleCode == roleCode)
            .FirstOrDefault();
        if (existing is not null && existing.IsDeleted == 0)
            throw new InvalidOperationException("ui.text.rolealreadyexists.message" + roleCode);
        if (existing is not null)
        {
            existing.RoleName = roleName;
            existing.IsEnabled = isEnabled;
            existing.SortOrder = NextSort<TaktSerialTxtRole>();
            existing.IsDeleted = 0;
            existing.DeletedBy = null;
            existing.DeletedAt = null;
            existing.UpdatedBy = TaktActor.Stamp(CurrentUser);
            existing.UpdatedAt = DateTime.Now;
            UpdateRow(existing);
            return;
        }

        InsertRow(new TaktSerialTxtRole
        {
            RoleCode = roleCode,
            RoleName = roleName,
            IsBuiltin = 0,
            IsEnabled = isEnabled,
            SortOrder = NextSort<TaktSerialTxtRole>(),
            CreatedBy = TaktActor.Stamp(CurrentUser)
        });
    }

    /// <summary>
    /// 更新角色名称与是否启用状态。
    /// </summary>
    /// <param name="id">
    /// 角色主键。
    /// </param>
    /// <param name="roleName">
    /// 角色名称。
    /// </param>
    /// <param name="isEnabled">
    /// 1=是否启用，0=停用。
    /// </param>
    internal void SaveRole(long id, string roleName, int isEnabled)
    {
        Demand(TaktPermCodes.ActionRoleUpdate);
        roleName = (roleName ?? string.Empty).Trim();
        if (roleName.Length == 0)
            throw new InvalidOperationException("ui.text.rolenamecannotbeempty.required");
        if (!TaktRegexHelper.IsRoleName(roleName))
            throw new InvalidOperationException("ui.text.rolename.invalid");
        isEnabled = isEnabled == 0 ? 0 : 1;

        var db = _dbContext;
        db.EnsureLogTables();
        var role = LoadRows<TaktSerialTxtRole>(x => x.IsDeleted == 0 && x.Id == id)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.thecharacterdoesntexist.message");
        if (string.Equals(role.RoleCode, TaktUserRoles.Super, StringComparison.OrdinalIgnoreCase) && isEnabled == 0)
            throw new InvalidOperationException("ui.text.thesuperuserrolecannotbedeactivated.message");

        role.RoleName = roleName;
        role.IsEnabled = isEnabled;
        role.SortOrder = KeepOrNextSort<TaktSerialTxtRole>(role.SortOrder);
        role.UpdatedBy = TaktActor.Stamp(CurrentUser);
        role.UpdatedAt = DateTime.Now;
        UpdateRow(role);
        ReloadIfCurrentRole(role.RoleCode);
    }

    /// <summary>
    /// 软删除角色及其角色用户、角色菜单关联。
    /// </summary>
    /// <param name="id">
    /// 角色主键。
    /// </param>
    /// <remarks>
    /// super、enduser、guest 不能删除。
    /// IsDeleted：0=未删除，1=已删除。
    /// </remarks>
    internal void DeleteRole(long id)
    {
        Demand(TaktPermCodes.ActionRoleDelete);
        var db = _dbContext;
        db.EnsureLogTables();
        var role = LoadRows<TaktSerialTxtRole>(x => x.IsDeleted == 0 && x.Id == id)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.thecharacterdoesntexist.message");
        if (TaktUserRoles.IsKnown(role.RoleCode))
            throw new InvalidOperationException("ui.text.builtinrolescannotbedeleted.message" + role.RoleCode);

        role.IsDeleted = 1;
        role.DeletedBy = TaktActor.Stamp(CurrentUser);
        role.DeletedAt = DateTime.Now;
        role.UpdatedBy = TaktActor.Stamp(CurrentUser);
        role.UpdatedAt = DateTime.Now;
        UpdateRow(role);
        SoftDeleteRoleLinks(db, role.RoleCode);
        ReloadIfCurrentRole(role.RoleCode);
    }

    /// <summary>
    /// 新增菜单信息。
    /// </summary>
    /// <param name="menuCode">
    /// 菜单编码。
    /// </param>
    /// <param name="menuName">
    /// 菜单名称。
    /// </param>
    /// <param name="menuType">
    /// 菜单类型字典：目录、菜单、按钮。也可传入 dir、menu、btn。
    /// </param>
    /// <param name="permission">
    /// 权限编码。
    /// </param>
    /// <param name="parentId">
    /// 父菜单 Id。小于 1 时按 1 处理。
    /// </param>
    /// <param name="isEnabled">
    /// 1=是否启用，0=停用。
    /// </param>
    /// <remarks>
    /// 菜单编码为大写字母开头，其后为大写字母、数字或下划线。
    /// 已软删除的同一编码菜单会恢复并覆盖名称、类型、权限编码、父 Id 与是否启用状态。
    /// </remarks>
    internal void CreateCatalog(string menuCode, string menuName, string menuType, string permission, long parentId, int isEnabled)
    {
        Demand(TaktPermCodes.ActionMenuCreate);
        menuCode = (menuCode ?? string.Empty).Trim();
        menuName = (menuName ?? string.Empty).Trim();
        menuType = TaktMenuTypes.Normalize(menuType);
        permission = (permission ?? string.Empty).Trim();
        if (menuCode.Length == 0 || menuName.Length == 0 || menuType.Length == 0 || permission.Length == 0)
            throw new InvalidOperationException("ui.text.permissioncodenameandtypecannotbeempty.required");
        if (!TaktRegexHelper.IsMenuName(menuName))
            throw new InvalidOperationException("ui.text.permname.invalid");
        if (!TaktRegexHelper.IsMenuCode(menuCode))
            throw new InvalidOperationException("ui.text.menucode.invalid");
        if (!TaktRegexHelper.IsPermCode(permission))
            throw new InvalidOperationException("ui.text.thepermissioncodemustbealllowercaseandha4adbcb.message");
        isEnabled = isEnabled == 0 ? 0 : 1;

        var db = _dbContext;
        db.EnsureLogTables();
        var (resolvedParentId, menuLevel) = ResolveParent(parentId, 0);
        var existing = LoadRows<TaktSerialTxtMenu>(x => x.MenuCode == menuCode)
            .FirstOrDefault();
        if (existing is not null && existing.IsDeleted == 0)
            throw new InvalidOperationException("ui.text.permissionalreadyexists.message" + menuCode);
        if (existing is not null)
        {
            existing.MenuName = menuName;
            existing.MenuType = menuType;
            existing.Permission = permission;
            existing.ParentId = resolvedParentId;
            existing.MenuLevel = menuLevel;
            existing.IsLeaf = string.Equals(menuType, TaktMenuTypes.Button, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            existing.IsEnabled = isEnabled;
            existing.SortOrder = NextSort<TaktSerialTxtMenu>();
            existing.IsDeleted = 0;
            existing.DeletedBy = null;
            existing.DeletedAt = null;
            existing.UpdatedBy = TaktActor.Stamp(CurrentUser);
            existing.UpdatedAt = DateTime.Now;
            UpdateRow(existing);
            return;
        }

        InsertRow(new TaktSerialTxtMenu
        {
            MenuCode = menuCode,
            MenuName = menuName,
            MenuType = menuType,
            Permission = permission,
            ParentId = resolvedParentId,
            MenuLevel = menuLevel,
            IsLeaf = string.Equals(menuType, TaktMenuTypes.Button, StringComparison.OrdinalIgnoreCase) ? 1 : 0,
            IsVisible = 1,
            IsBuiltin = 0,
            IsEnabled = isEnabled,
            SortOrder = NextSort<TaktSerialTxtMenu>(),
            CreatedBy = TaktActor.Stamp(CurrentUser)
        });
    }

    /// <summary>
    /// 更新菜单名称、类型、父 Id 与是否启用状态。
    /// </summary>
    /// <param name="id">
    /// 权限主键。
    /// </param>
    /// <param name="menuName">
    /// 菜单名称。
    /// </param>
    /// <param name="menuType">
    /// 菜单类型字典：目录、菜单、按钮。也可传入 dir、menu、btn。
    /// </param>
    /// <param name="permission">
    /// 权限编码。
    /// </param>
    /// <param name="parentId">
    /// 父菜单 Id。小于 1 时按 1 处理。
    /// </param>
    /// <param name="isEnabled">
    /// 1=是否启用，0=停用。
    /// </param>
    internal void SaveCatalog(long id, string menuName, string menuType, string permission, long parentId, int isEnabled)
    {
        Demand(TaktPermCodes.ActionMenuUpdate);
        menuName = (menuName ?? string.Empty).Trim();
        menuType = TaktMenuTypes.Normalize(menuType);
        permission = (permission ?? string.Empty).Trim();
        if (menuName.Length == 0 || menuType.Length == 0 || permission.Length == 0)
            throw new InvalidOperationException("ui.text.permissionnameandtypecannotbeempty.required");
        if (!TaktRegexHelper.IsMenuName(menuName))
            throw new InvalidOperationException("ui.text.permname.invalid");
        if (!TaktRegexHelper.IsPermCode(permission))
            throw new InvalidOperationException("ui.text.thepermissioncodemustbealllowercaseandha4adbcb.message");
        isEnabled = isEnabled == 0 ? 0 : 1;

        var db = _dbContext;
        db.EnsureLogTables();
        var perm = LoadRows<TaktSerialTxtMenu>(x => x.IsDeleted == 0 && x.Id == id)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.permissiondoesnotexist.message");
        var (resolvedParentId, menuLevel) = ResolveParent(parentId, perm.Id);
        perm.MenuName = menuName;
        perm.MenuType = menuType;
        perm.Permission = permission;
        perm.ParentId = resolvedParentId;
        perm.MenuLevel = menuLevel;
        perm.IsLeaf = string.Equals(menuType, TaktMenuTypes.Button, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        perm.IsEnabled = isEnabled;
        perm.SortOrder = KeepOrNextSort<TaktSerialTxtMenu>(perm.SortOrder);
        perm.UpdatedBy = TaktActor.Stamp(CurrentUser);
        perm.UpdatedAt = DateTime.Now;
        UpdateRow(perm);
    }

    /// <summary>
    /// 解析父菜单 Id 与层级。
    /// </summary>
    /// <param name="parentId">
    /// 父菜单 Id。
    /// </param>
    /// <param name="selfId">
    /// 当前行 Id。新增时为 0。
    /// </param>
    /// <returns>
    /// 父菜单 Id 与菜单层级。
    /// </returns>
    /// <remarks>
    /// 顶级菜单 ParentId 为 1、MenuLevel 为 1。ParentId 小于 1 时按 1 处理。
    /// </remarks>
    private (long ParentId, int MenuLevel) ResolveParent(long parentId, long selfId)
    {
        if (parentId < 1)
            parentId = TaktPermCodes.RootParentId;
        if (parentId == TaktPermCodes.RootParentId)
            return (TaktPermCodes.RootParentId, 1);
        if (selfId > 0 && parentId == selfId)
            throw new InvalidOperationException("ui.text.parentid.invalid");

        var parent = LoadRows<TaktSerialTxtMenu>(x => x.IsDeleted == 0 && x.Id == parentId)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.parentid.invalid");
        return (parent.Id, parent.MenuLevel + 1);
    }

    /// <summary>
    /// 软删除权限及其角色菜单关联。
    /// </summary>
    /// <param name="id">
    /// 权限主键。
    /// </param>
    /// <remarks>
    /// IsDeleted：0=未删除，1=已删除。
    /// </remarks>
    internal void DeleteCatalog(long id)
    {
        Demand(TaktPermCodes.ActionMenuDelete);
        var db = _dbContext;
        db.EnsureLogTables();
        var perm = LoadRows<TaktSerialTxtMenu>(x => x.IsDeleted == 0 && x.Id == id)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.permissiondoesnotexist.message");
        perm.IsDeleted = 1;
        perm.DeletedBy = TaktActor.Stamp(CurrentUser);
        perm.DeletedAt = DateTime.Now;
        perm.UpdatedBy = TaktActor.Stamp(CurrentUser);
        perm.UpdatedAt = DateTime.Now;
        UpdateRow(perm);
        SoftDeleteGrantsByPerm(db, perm.MenuCode);
        _rbac.Reload();
    }

    /// <summary>
    /// 软删除一条角色菜单。
    /// </summary>
    /// <param name="id">
    /// 角色菜单主键。
    /// </param>
    /// <remarks>
    /// IsDeleted：0=未删除，1=已删除。
    /// </remarks>
    internal void DeleteGrant(long id)
    {
        Demand(TaktPermCodes.ActionRoleMenuDelete);
        var db = _dbContext;
        db.EnsureLogTables();
        var grant = LoadRows<TaktSerialTxtRoleMenu>(x => x.IsDeleted == 0 && x.Id == id)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.rolepermissionsdonotexist.message");
        grant.IsDeleted = 1;
        grant.DeletedBy = TaktActor.Stamp(CurrentUser);
        grant.DeletedAt = DateTime.Now;
        grant.UpdatedBy = TaktActor.Stamp(CurrentUser);
        grant.UpdatedAt = DateTime.Now;
        UpdateRow(grant);
        ReloadIfCurrentRole(grant.RoleCode);
    }

    /// <summary>
    /// 软删除一条角色用户关联。
    /// </summary>
    /// <param name="id">
    /// 角色用户主键。
    /// </param>
    /// <remarks>
    /// admin 的 super 关联不能删除。
    /// IsDeleted：0=未删除，1=已删除。
    /// </remarks>
    internal void DeleteUserRole(long id)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionUserRoleDelete, out var deny))
            throw new InvalidOperationException(deny);

        var db = _dbContext;
        db.EnsureLogTables();
        var row = LoadRows<TaktSerialTxtUserRole>(x => x.IsDeleted == 0 && x.Id == id)
            .FirstOrDefault()
            ?? throw new InvalidOperationException("ui.text.userroledoesnotexist.message");
        if (string.Equals(row.UserCode, TaktPermCodes.UserAdmin, StringComparison.OrdinalIgnoreCase)
            && string.Equals(row.RoleCode, TaktUserRoles.Super, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("ui.text.adminmustmaintainthesuperuserrole.message");

        row.IsDeleted = 1;
        row.DeletedBy = TaktActor.Stamp(CurrentUser);
        row.DeletedAt = DateTime.Now;
        row.UpdatedBy = TaktActor.Stamp(CurrentUser);
        row.UpdatedAt = DateTime.Now;
        UpdateRow(row);
        if (string.Equals(row.UserCode, CurrentUser, StringComparison.OrdinalIgnoreCase))
            _rbac.Reload();
    }

    /// <summary>
    /// 校验指定权限标识。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    private void Demand(string permCode)
    {
        if (!_rbac.TryDemand(permCode, out var deny))
            throw new InvalidOperationException(deny);
    }

    /// <summary>
    /// 规范化用户类型。
    /// </summary>
    /// <param name="userType">
    /// 用户类型。
    /// </param>
    /// <returns>
    /// super、enduser 或 guest。
    /// </returns>
    private static string NormalizeUserType(string? userType)
    {
        var value = (userType ?? string.Empty).Trim();
        if (string.Equals(value, TaktUserRoles.Super, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, TaktUserRoles.SuperName, StringComparison.OrdinalIgnoreCase))
            return TaktUserRoles.Super;
        if (string.Equals(value, TaktUserRoles.EndUser, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, TaktUserRoles.EndUserName, StringComparison.OrdinalIgnoreCase))
            return TaktUserRoles.EndUser;
        if (string.Equals(value, TaktUserRoles.Guest, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, TaktUserRoles.GuestName, StringComparison.OrdinalIgnoreCase)
           )
            return TaktUserRoles.Guest;
        throw new InvalidOperationException("ui.text.theusertypemustbesuperuserguestuserorenduser.message");
    }

    /// <summary>
    /// 当前用户拥有该角色时重新加载权限。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    private void ReloadIfCurrentRole(string roleCode)
    {
        if (_rbac.HasRole(roleCode))
            _rbac.Reload();
    }

    /// <summary>
    /// 软删除指定用户的角色用户关联。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    private void SoftDeleteUserRoles(ITaktDbContext db, string userName)
    {
        var rows = LoadRows<TaktSerialTxtUserRole>(x => x.IsDeleted == 0 && x.UserCode == userName);
        foreach (var row in rows)
        {
            row.IsDeleted = 1;
            row.DeletedBy = TaktActor.Stamp(CurrentUser);
            row.DeletedAt = DateTime.Now;
            row.UpdatedBy = TaktActor.Stamp(CurrentUser);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
        }
    }

    /// <summary>
    /// 软删除指定角色的角色用户与角色菜单。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    private void SoftDeleteRoleLinks(ITaktDbContext db, string roleCode)
    {
        var userRoles = LoadRows<TaktSerialTxtUserRole>(x => x.IsDeleted == 0 && x.RoleCode == roleCode);
        foreach (var row in userRoles)
        {
            row.IsDeleted = 1;
            row.DeletedBy = TaktActor.Stamp(CurrentUser);
            row.DeletedAt = DateTime.Now;
            row.UpdatedBy = TaktActor.Stamp(CurrentUser);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
        }

        var grants = LoadRows<TaktSerialTxtRoleMenu>(x => x.IsDeleted == 0 && x.RoleCode == roleCode);
        foreach (var row in grants)
        {
            row.IsDeleted = 1;
            row.DeletedBy = TaktActor.Stamp(CurrentUser);
            row.DeletedAt = DateTime.Now;
            row.UpdatedBy = TaktActor.Stamp(CurrentUser);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
        }
    }

    /// <summary>
    /// 软删除指定菜单编码的角色菜单。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="menuCode">
    /// 菜单编码。
    /// </param>
    private void SoftDeleteGrantsByPerm(ITaktDbContext db, string menuCode)
    {
        var grants = LoadRows<TaktSerialTxtRoleMenu>(x => x.IsDeleted == 0 && x.MenuCode == menuCode);
        foreach (var row in grants)
        {
            row.IsDeleted = 1;
            row.DeletedBy = TaktActor.Stamp(CurrentUser);
            row.DeletedAt = DateTime.Now;
            row.UpdatedBy = TaktActor.Stamp(CurrentUser);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
        }
    }

    /// <summary>
    /// 校验用户存在且是否启用。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 已是否启用的用户。
    /// </returns>
    private TaktSerialTxtUser RequireEnabledUser(ITaktDbContext db, string userName)
    {
        var user = LoadRows<TaktSerialTxtUser>(x => x.IsDeleted == 0 && x.UserCode == userName)
            .FirstOrDefault();
        if (user is null)
            throw new InvalidOperationException("ui.text.userdoesnotexist2.message" + userName);
        if (user.IsEnabled == 0)
            throw new InvalidOperationException("ui.text.userdeactivated.message" + userName);
        return user;
    }

    /// <summary>
    /// 校验角色存在且是否启用。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <returns>
    /// 已是否启用的角色。
    /// </returns>
    private TaktSerialTxtRole RequireEnabledRole(ITaktDbContext db, string roleCode)
    {
        var role = LoadRows<TaktSerialTxtRole>(x => x.IsDeleted == 0 && x.RoleCode == roleCode)
            .FirstOrDefault();
        if (role is null)
            throw new InvalidOperationException("ui.text.roledoesnotexist.message" + roleCode);
        if (role.IsEnabled == 0)
            throw new InvalidOperationException("ui.text.rolehasbeendeactivated.message" + roleCode);
        return role;
    }

    /// <summary>
    /// 用角色表填充角色名称。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="rows">
    /// 角色菜单行。
    /// </param>
    private void FillGrantRoleNames(ITaktDbContext db, List<TaktSerialTxtRoleMenu> rows)
    {
        var names = LoadRoleNames(db);
        var permissions = LoadRows<TaktSerialTxtMenu>(x => x.IsDeleted == 0)
            .GroupBy(x => x.MenuCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().Permission, StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
        {
            row.RoleName = names.TryGetValue(row.RoleCode, out var name) ? name : row.RoleCode;
            row.Permission = permissions.TryGetValue(row.MenuCode, out var permission) ? permission : string.Empty;
        }
    }

    /// <summary>
    /// 用角色表填充角色用户名称。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="rows">
    /// 角色用户行。
    /// </param>
    private void FillUserRoleNames(ITaktDbContext db, List<TaktSerialTxtUserRole> rows)
    {
        var names = LoadRoleNames(db);
        foreach (var row in rows)
            row.RoleName = names.TryGetValue(row.RoleCode, out var name) ? name : row.RoleCode;
    }

    /// <summary>
    /// 读取角色编码到名称。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <returns>
    /// 角色名称字典。
    /// </returns>
    private Dictionary<string, string> LoadRoleNames(ITaktDbContext db)
        => LoadRows<TaktSerialTxtRole>(x => x.IsDeleted == 0)
            .GroupBy(x => x.RoleCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().RoleName, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 写入缺失的角色用户关联，已删除则恢复。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="createdBy">
    /// 创建人。
    /// </param>
    private void EnsureUserRole(ITaktDbContext db, string userName, string roleCode, string createdBy)
    {
        var existing = LoadRows<TaktSerialTxtUserRole>(x => x.UserCode == userName && x.RoleCode == roleCode)
            .FirstOrDefault();
        if (existing is null)
        {
            InsertRow(new TaktSerialTxtUserRole
            {
                UserCode = userName,
                RoleCode = roleCode,
                CreatedBy = TaktActor.Stamp(createdBy)
            });
            return;
        }

        if (existing.IsDeleted == 0)
            return;
        existing.IsDeleted = 0;
        existing.DeletedBy = null;
        existing.DeletedAt = null;
        existing.UpdatedBy = TaktActor.Stamp(createdBy);
        existing.UpdatedAt = DateTime.Now;
        UpdateRow(existing);
    }

    /// <summary>
    /// 替换用户的角色关联，保留目标角色。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="updatedBy">
    /// 更新人。
    /// </param>
    private void ReplaceUserRole(ITaktDbContext db, string userName, string roleCode, string updatedBy)
    {
        var rows = LoadRows<TaktSerialTxtUserRole>(x => x.UserCode == userName);
        foreach (var row in rows)
        {
            if (string.Equals(row.RoleCode, roleCode, StringComparison.OrdinalIgnoreCase))
            {
                if (row.IsDeleted == 0)
                    continue;
                row.IsDeleted = 0;
                row.DeletedBy = null;
                row.DeletedAt = null;
                row.UpdatedBy = TaktActor.Stamp(updatedBy);
                row.UpdatedAt = DateTime.Now;
                UpdateRow(row);
                continue;
            }

            if (row.IsDeleted != 0)
                continue;
            row.IsDeleted = 1;
            row.DeletedBy = TaktActor.Stamp(updatedBy);
            row.DeletedAt = DateTime.Now;
            row.UpdatedBy = TaktActor.Stamp(updatedBy);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
        }

        if (rows.All(x => !string.Equals(x.RoleCode, roleCode, StringComparison.OrdinalIgnoreCase)))
        {
            InsertRow(new TaktSerialTxtUserRole
            {
                UserCode = userName,
                RoleCode = roleCode,
                CreatedBy = TaktActor.Stamp(updatedBy)
            });
        }
    }

    /// <summary>
    /// 替换用户的角色关联，保留已选中角色。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="roleCodes">
    /// 已选中角色编码。
    /// </param>
    /// <param name="updatedBy">
    /// 更新人。
    /// </param>
    private void ReplaceUserRoles(
        ITaktDbContext db,
        string userName,
        IReadOnlyList<string> roleCodes,
        string updatedBy)
    {
        var selected = roleCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var rows = LoadRows<TaktSerialTxtUserRole>(x => x.UserCode == userName);
        foreach (var row in rows)
        {
            if (selected.Contains(row.RoleCode))
            {
                if (row.IsDeleted == 0)
                    continue;
                row.IsDeleted = 0;
                row.DeletedBy = null;
                row.DeletedAt = null;
                row.UpdatedBy = TaktActor.Stamp(updatedBy);
                row.UpdatedAt = DateTime.Now;
                UpdateRow(row);
                continue;
            }

            if (row.IsDeleted != 0)
                continue;
            row.IsDeleted = 1;
            row.DeletedBy = TaktActor.Stamp(updatedBy);
            row.DeletedAt = DateTime.Now;
            row.UpdatedBy = TaktActor.Stamp(updatedBy);
            row.UpdatedAt = DateTime.Now;
            UpdateRow(row);
        }

        foreach (var roleCode in roleCodes)
        {
            if (rows.Any(x => string.Equals(x.RoleCode, roleCode, StringComparison.OrdinalIgnoreCase)))
                continue;
            InsertRow(new TaktSerialTxtUserRole
            {
                UserCode = userName,
                RoleCode = roleCode,
                CreatedBy = TaktActor.Stamp(updatedBy)
            });
        }
    }

    /// <summary>
    /// 取得指定实体的通用仓储。
    /// </summary>
    /// <typeparam name="TEntity">
    /// 实体类型。
    /// </typeparam>
    /// <returns>
    /// 通用仓储。
    /// </returns>
    private ITaktRepository<TEntity> RepositoryOf<TEntity>()
        where TEntity : class, new()
        => (ITaktRepository<TEntity>)_repositories[typeof(TEntity)];

    /// <summary>
    /// 通过通用仓储读取实体，包含已删除行。
    /// </summary>
    /// <typeparam name="TEntity">
    /// 实体类型。
    /// </typeparam>
    /// <param name="predicate">
    /// 查询条件。为空时读取全部。
    /// </param>
    /// <returns>
    /// 实体列表。
    /// </returns>
    private List<TEntity> LoadRows<TEntity>(Expression<Func<TEntity, bool>>? predicate = null)
        where TEntity : class, new()
        => RepositoryOf<TEntity>().GetListAsync(predicate ?? (x => true), true).ConfigureAwait(false).GetAwaiter().GetResult();

    /// <summary>
    /// 通过通用仓储新增实体。
    /// </summary>
    /// <typeparam name="TEntity">
    /// 实体类型。
    /// </typeparam>
    /// <param name="entity">
    /// 实体。
    /// </param>
    private void InsertRow<TEntity>(TEntity entity)
        where TEntity : class, new()
        => RepositoryOf<TEntity>().CreateAsync(entity).ConfigureAwait(false).GetAwaiter().GetResult();

    /// <summary>
    /// 通过通用仓储批量新增实体。
    /// </summary>
    /// <typeparam name="TEntity">
    /// 实体类型。
    /// </typeparam>
    /// <param name="entities">
    /// 实体列表。
    /// </param>
    private void InsertRow<TEntity>(List<TEntity> entities)
        where TEntity : class, new()
        => RepositoryOf<TEntity>().CreateRangeAsync(entities).ConfigureAwait(false).GetAwaiter().GetResult();

    /// <summary>
    /// 通过通用仓储更新实体。
    /// </summary>
    /// <typeparam name="TEntity">
    /// 实体类型。
    /// </typeparam>
    /// <param name="entity">
    /// 实体。
    /// </param>
    private void UpdateRow<TEntity>(TEntity entity)
        where TEntity : class, new()
        => RepositoryOf<TEntity>().UpdateAsync(entity).ConfigureAwait(false).GetAwaiter().GetResult();

    /// <summary>
    /// 读取下一排序号。
    /// </summary>
    /// <typeparam name="TEntity">
    /// 含 SortOrder 的实体类型。
    /// </typeparam>
    /// <returns>
    /// 下一排序号。
    /// </returns>
    private int NextSort<TEntity>()
        where TEntity : class, new()
    {
        var property = typeof(TEntity).GetProperty("SortOrder") ?? throw new InvalidOperationException(typeof(TEntity).Name + "ui.text.text6b3faf86.message");
        var max = LoadRows<TEntity>().Select(x => (int)property.GetValue(x)!).DefaultIfEmpty(0).Max();
        return TaktSortOrder.Next(max);
    }

    /// <summary>
    /// 保留已有正数排序号，否则改用下一号。
    /// </summary>
    /// <typeparam name="TEntity">
    /// 含 SortOrder 的实体类型。
    /// </typeparam>
    /// <param name="sortOrder">
    /// 当前排序号。
    /// </param>
    /// <returns>
    /// 排序号。
    /// </returns>
    private int KeepOrNextSort<TEntity>(int sortOrder)
        where TEntity : class, new()
        => sortOrder > 0 ? sortOrder : NextSort<TEntity>();
    /// <summary>
    /// 去掉空白并按忽略大小写去重。
    /// </summary>
    /// <param name="values">
    /// 原始编码。
    /// </param>
    /// <returns>
    /// 规范化后的编码。
    /// </returns>
    private static List<string> NormalizeKeys(IReadOnlyList<string>? values)
    {
        return (values ?? [])
            .Select(x => (x ?? string.Empty).Trim())
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// 通用实体仓储。
    /// </summary>
    private readonly ITaktRepository<TaktSerialTxtMenu> _serialTxtPermRepository;

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSerialTxtMenuDto>> GetSerialTxtMenuListAsync(TaktSerialTxtMenuQueryDto? query)
    {
        query ??= new TaktSerialTxtMenuQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _serialTxtPermRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktSerialTxtMenuDto>
        {
            Items = data.Adapt<List<TaktSerialTxtMenuDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 按主键读取。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktSerialTxtMenuDto?> GetSerialTxtMenuByIdAsync(long id)
    {
        var entity = await _serialTxtPermRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktSerialTxtMenuDto>();
    }

    /// <summary>
    /// 新增。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public Task<TaktSerialTxtMenuDto> CreateSerialTxtMenuAsync(TaktSerialTxtMenuCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            CreateCatalog(dto.MenuCode, dto.MenuName, dto.MenuType, dto.Permission, dto.ParentId, dto.IsEnabled);
            StoreBaseFields(x => string.Equals(x.MenuCode, (dto.MenuCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase), dto.ExtField, dto.Remark);
            var code = (dto.MenuCode ?? string.Empty).Trim();
            var entity = _serialTxtPermRepository.GetAllAsync().ConfigureAwait(false).GetAwaiter().GetResult().FirstOrDefault(x => string.Equals(x.MenuCode, code, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException("ui.text.text3d450816.message" + code);
            return entity.Adapt<TaktSerialTxtMenuDto>();
        });

    /// <summary>
    /// 更新。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public Task<TaktSerialTxtMenuDto> UpdateSerialTxtMenuAsync(TaktSerialTxtMenuUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            SaveCatalog(dto.Id, dto.MenuName, dto.MenuType, dto.Permission, dto.ParentId, dto.IsEnabled);
            StoreBaseFields(x => x.Id == dto.Id, dto.ExtField, dto.Remark);
            return (_serialTxtPermRepository.GetByIdAsync(dto.Id).GetAwaiter().GetResult())?.Adapt<TaktSerialTxtMenuDto>() ?? throw new InvalidOperationException("ui.text.permissiondoesnotexist.message");
        });

    /// <summary>
    /// 删除。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public Task DeleteSerialTxtMenuAsync(long id)
        => Task.Run(() => DeleteCatalog(id));

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public Task<(string fileName, byte[] content)> GetSerialTxtMenuTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtMenuImportDto), sheetName, fileName));

    /// <summary>
    /// 从 Excel 导入。
    /// </summary>
    /// <param name="fileStream">
    /// Excel 文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时读取第一张工作表。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误说明。
    /// </returns>
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtMenuAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtMenuImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid,
            row =>
            {
                var existing = _serialTxtPermRepository.GetAllAsync().ConfigureAwait(false).GetAwaiter().GetResult().FirstOrDefault(x => string.Equals(x.MenuCode, row.MenuCode?.Trim(), StringComparison.OrdinalIgnoreCase));
                if (existing is null)
                    CreateCatalog(row.MenuCode, row.MenuName, row.MenuType, row.Permission, row.ParentId, row.IsEnabled);
                else
                    SaveCatalog(existing.Id, row.MenuName, row.MenuType, row.Permission, row.ParentId, row.IsEnabled);
                StoreBaseFields(x => string.Equals(x.MenuCode, (row.MenuCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase), row.ExtField, row.Remark);
            }));

    /// <summary>
    /// 导出 Excel。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtMenuAsync(TaktSerialTxtMenuQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _serialTxtPermRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSerialTxtMenuExportDto>>(), sheetName, fileName);
    }
    /// <summary>
    /// 保存扩展字段和备注。
    /// </summary>
    /// <remarks>
    /// 扩展字段和备注都为空时不改动已有值。
    /// </remarks>
    /// <param name="match">
    /// 定位已保存行。
    /// </param>
    /// <param name="extField">
    /// 扩展字段。
    /// </param>
    /// <param name="remark">
    /// 备注。
    /// </param>
    private void StoreBaseFields(Func<TaktSerialTxtMenu, bool> match, string? extField, string? remark)
    {
        if (extField is null && remark is null)
            return;

        var entity = _serialTxtPermRepository.GetListAsync(x => true, true).GetAwaiter().GetResult().FirstOrDefault(match);
        if (entity is null)
            return;

        entity.ApplyBaseFields(extField, remark);
        _serialTxtPermRepository.UpdateAsync(entity).GetAwaiter().GetResult();
    }

    /// <summary>
    /// 组装查询表达式。
    /// </summary>
    /// <param name="queryDto">
    /// 查询条件。空值不过滤。
    /// </param>
    /// <returns>
    /// 实体查询表达式。
    /// </returns>
    /// <remarks>
    /// Keyword 匹配字符串字段。日期条件使用 Start、End 后缀。未指定删除标记时排除已删除行。
    /// </remarks>
    private static Expression<Func<TaktSerialTxtMenu, bool>> QueryExpression(TaktSerialTxtMenuQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtMenuQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtMenu>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        var parentIdKeyword = long.TryParse(keyword, out var parsedParentId) ? parsedParentId : (long?)null;
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.MenuCode != null && x.MenuCode.Contains(keyword)) ||
                (x.MenuName != null && x.MenuName.Contains(keyword)) ||
                (x.MenuType != null && x.MenuType.Contains(keyword)) ||
                (parentIdKeyword != null && x.ParentId == parentIdKeyword.Value) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.MenuCode))
            exp = exp.And(x => x.MenuCode != null && x.MenuCode.Contains(queryDto.MenuCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.MenuName))
            exp = exp.And(x => x.MenuName != null && x.MenuName.Contains(queryDto.MenuName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.MenuType))
            exp = exp.And(x => x.MenuType != null && x.MenuType.Contains(queryDto.MenuType.Trim()));

        if (queryDto.ParentId is not null)
            exp = exp.And(x => x.ParentId == queryDto.ParentId.Value);

        if (queryDto.SortOrder is not null)
            exp = exp.And(x => x.SortOrder == queryDto.SortOrder.Value);

        if (queryDto.IsEnabled is not null)
            exp = exp.And(x => x.IsEnabled == queryDto.IsEnabled.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedBy))
            exp = exp.And(x => x.CreatedBy != null && x.CreatedBy.Contains(queryDto.CreatedBy.Trim()));

        if (queryDto.CreatedAtStart is not null)
            exp = exp.And(x => x.CreatedAt >= queryDto.CreatedAtStart.Value);

        if (queryDto.CreatedAtEnd is not null)
        {
            var createdAtEnd = queryDto.CreatedAtEnd.Value;
            if (createdAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var createdAtNext = createdAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.CreatedAt < createdAtNext);
            }
            else
            {
                exp = exp.And(x => x.CreatedAt <= createdAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedBy))
            exp = exp.And(x => x.UpdatedBy != null && x.UpdatedBy.Contains(queryDto.UpdatedBy.Trim()));

        if (queryDto.UpdatedAtStart is not null)
            exp = exp.And(x => x.UpdatedAt >= queryDto.UpdatedAtStart.Value);

        if (queryDto.UpdatedAtEnd is not null)
        {
            var updatedAtEnd = queryDto.UpdatedAtEnd.Value;
            if (updatedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var updatedAtNext = updatedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.UpdatedAt < updatedAtNext);
            }
            else
            {
                exp = exp.And(x => x.UpdatedAt <= updatedAtEnd);
            }
        }

        if (queryDto.IsDeleted is not null)
            exp = exp.And(x => x.IsDeleted == queryDto.IsDeleted.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedBy))
            exp = exp.And(x => x.DeletedBy != null && x.DeletedBy.Contains(queryDto.DeletedBy.Trim()));

        if (queryDto.DeletedAtStart is not null)
            exp = exp.And(x => x.DeletedAt >= queryDto.DeletedAtStart.Value);

        if (queryDto.DeletedAtEnd is not null)
        {
            var deletedAtEnd = queryDto.DeletedAtEnd.Value;
            if (deletedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var deletedAtNext = deletedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.DeletedAt < deletedAtNext);
            }
            else
            {
                exp = exp.And(x => x.DeletedAt <= deletedAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ExtField))
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(queryDto.ExtField.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(queryDto.Remark.Trim()));

        return exp.ToExpression();
    }
}
