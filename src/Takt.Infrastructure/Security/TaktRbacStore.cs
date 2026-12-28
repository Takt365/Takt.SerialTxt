// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Security
// 文件名称：TaktRbacStore.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：从用户、角色、角色用户、角色菜单与菜单表读取 RBAC 数据。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Constants;
using Takt.Models.Entities.Auth;
using Takt.Models.Ports;
using Takt.Models.Rbac;
using Takt.Models.Repositories;
using Takt.Models.Security;

namespace Takt.Infrastructure.Security;

/// <summary>
/// RBAC 数据存储。
/// </summary>
/// <remarks>
/// 通过通用仓储读取用户、角色、角色用户、角色菜单和菜单目录。
/// 授权快照中的权限编码取自菜单行的 Permission。
/// 授予目录或菜单时，派生其下目录、菜单与按钮的权限标识。
/// </remarks>
public sealed class TaktRbacStore : ITaktRbacStore
{
    private readonly ITaktDbContext _dbContext;
    private readonly ITaktRepository<TaktSerialTxtUser> _userRepository;
    private readonly ITaktRepository<TaktSerialTxtRole> _roleRepository;
    private readonly ITaktRepository<TaktSerialTxtUserRole> _userRoleRepository;
    private readonly ITaktRepository<TaktSerialTxtRoleMenu> _roleMenuRepository;
    private readonly ITaktRepository<TaktSerialTxtMenu> _menuRepository;

    /// <summary>
    /// 构造 RBAC 数据存储。
    /// </summary>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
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
    /// <param name="roleMenuRepository">
    /// 角色菜单仓储。
    /// </param>
    /// <param name="menuRepository">
    /// 菜单仓储。
    /// </param>
    public TaktRbacStore(
        ITaktDbContext dbContext,
        ITaktRepository<TaktSerialTxtUser> userRepository,
        ITaktRepository<TaktSerialTxtRole> roleRepository,
        ITaktRepository<TaktSerialTxtUserRole> userRoleRepository,
        ITaktRepository<TaktSerialTxtRoleMenu> roleMenuRepository,
        ITaktRepository<TaktSerialTxtMenu> menuRepository)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _userRoleRepository = userRoleRepository ?? throw new ArgumentNullException(nameof(userRoleRepository));
        _roleMenuRepository = roleMenuRepository ?? throw new ArgumentNullException(nameof(roleMenuRepository));
        _menuRepository = menuRepository ?? throw new ArgumentNullException(nameof(menuRepository));
    }

    /// <summary>
    /// 准备权限表与内置角色。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    public void Prepare(string userName)
    {
        _dbContext.EnsureLogTables();
        EnsureBuiltinRoles(userName);
    }

    /// <summary>
    /// 读取指定用户的授权快照。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 用户、角色、授权与权限目录。
    /// </returns>
    public TaktRbacSnapshot ReadSnapshot(string userName)
    {
        var snapshot = ReadUser(userName);
        snapshot.Roles = ReadRoles(userName);
        var permissions = ReadPermissions(snapshot.Roles.Select(role => role.RoleCode).ToList());
        snapshot.Grants = permissions.Grants;
        snapshot.Permissions = permissions.Permissions;
        return snapshot;
    }

    /// <summary>
    /// 校验并读取登录用户。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 仅包含已验证用户的快照。
    /// </returns>
    /// <remarks>
    /// 用户不存在或已停用时抛出异常。
    /// </remarks>
    public TaktRbacSnapshot ReadUser(string userName)
    {
        var user = _userRepository.GetListAsync(x => x.IsDeleted == 0 && x.UserCode == userName, true)
            .ConfigureAwait(false).GetAwaiter().GetResult()
            .FirstOrDefault();
        if (user is null)
            throw new InvalidOperationException("用户不存在：" + userName);
        if (user.IsEnabled == 0)
            throw new InvalidOperationException("用户已停用：" + userName);

        return new TaktRbacSnapshot
        {
            User = new TaktRbacUser
            {
                UserCode = user.UserCode,
                UserName = user.UserName ?? string.Empty,
                NickName = user.NickName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                UserType = user.UserType ?? string.Empty,
                Avatar = user.Avatar ?? string.Empty,
                IsEnabled = user.IsEnabled,
            }
        };
    }

    /// <summary>
    /// 读取指定用户已启用的角色。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 已启用角色清单。
    /// </returns>
    public List<TaktRbacRole> ReadRoles(string userName)
    {
        var roles = _roleRepository.GetListAsync(x => x.IsDeleted == 0, true)
            .ConfigureAwait(false).GetAwaiter().GetResult();
        var enabledRoles = roles
            .Where(x => x.IsEnabled != 0)
            .GroupBy(x => x.RoleCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        var links = _userRoleRepository.GetListAsync(x => x.IsDeleted == 0 && x.UserCode == userName, true)
            .ConfigureAwait(false).GetAwaiter().GetResult();
        var roleCodes = links
            .Select(x => x.RoleCode.Trim())
            .Where(x => x.Length > 0 && enabledRoles.ContainsKey(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return roleCodes.Select(code =>
        {
            var role = enabledRoles[code];
            return new TaktRbacRole
            {
                RoleCode = role.RoleCode,
                RoleName = role.RoleName ?? string.Empty,
                IsBuiltin = role.IsBuiltin,
                IsEnabled = role.IsEnabled,
            };
        }).ToList();
    }

    /// <summary>
    /// 读取指定角色的授权与权限目录。
    /// </summary>
    /// <param name="roleCodes">
    /// 已加载的角色编码。
    /// </param>
    /// <returns>
    /// 包含授权与权限目录的快照。
    /// </returns>
    public TaktRbacSnapshot ReadPermissions(IReadOnlyList<string> roleCodes)
    {
        ArgumentNullException.ThrowIfNull(roleCodes);
        var roles = _roleRepository.GetListAsync(x => x.IsDeleted == 0, true)
            .ConfigureAwait(false).GetAwaiter().GetResult();
        var roleNames = roles
            .GroupBy(x => x.RoleCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().RoleName, StringComparer.OrdinalIgnoreCase);
        var grants = roleCodes.Count == 0
            ? []
            : _roleMenuRepository.GetListAsync(x => x.IsDeleted == 0 && roleCodes.Contains(x.RoleCode), true)
                .ConfigureAwait(false).GetAwaiter().GetResult();
        var menus = _menuRepository.GetListAsync(x => x.IsDeleted == 0, true)
            .ConfigureAwait(false).GetAwaiter().GetResult();
        var menuByCode = menus
            .GroupBy(x => x.MenuCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        var children = menus
            .Where(x => x.ParentId != TaktPermCodes.RootParentId && x.Id != x.ParentId)
            .GroupBy(x => x.ParentId)
            .ToDictionary(x => x.Key, x => x.ToList());

        var snapshotGrants = new List<TaktRbacGrant>();
        foreach (var row in grants)
        {
            if (!menuByCode.TryGetValue(row.MenuCode, out var menu))
                continue;
            var roleName = roleNames.TryGetValue(row.RoleCode, out var name) ? name : row.RoleCode;
            snapshotGrants.Add(new TaktRbacGrant
            {
                RoleCode = row.RoleCode,
                RoleName = roleName,
                PermCode = menu.Permission,
                IsGranted = row.IsGranted,
            });
            if (row.IsGranted == 0 || !TaktMenuTypes.IsContainer(menu.MenuType))
                continue;
            foreach (var descendant in Descendants(menu.Id, children))
            {
                if (string.IsNullOrWhiteSpace(descendant.Permission))
                    continue;
                snapshotGrants.Add(new TaktRbacGrant
                {
                    RoleCode = row.RoleCode,
                    RoleName = roleName,
                    PermCode = descendant.Permission,
                    IsGranted = 1,
                });
            }
        }

        return new TaktRbacSnapshot
        {
            Grants = snapshotGrants,
            Permissions = menus.Select(row => new TaktRbacPermission
            {
                PermCode = row.Permission,
                PermName = row.MenuName ?? string.Empty,
                PermType = row.MenuType ?? string.Empty,
                ParentId = row.ParentId,
                IsEnabled = row.IsEnabled,
            }).ToList(),
        };
    }

    /// <summary>
    /// 收集指定菜单下的全部子孙节点。
    /// </summary>
    /// <param name="menuId">
    /// 父菜单 Id。
    /// </param>
    /// <param name="children">
    /// 父 Id 到子节点。
    /// </param>
    /// <returns>
    /// 子孙菜单行。
    /// </returns>
    private static List<TaktSerialTxtMenu> Descendants(
        long menuId,
        IReadOnlyDictionary<long, List<TaktSerialTxtMenu>> children)
    {
        var result = new List<TaktSerialTxtMenu>();
        var stack = new Stack<long>();
        stack.Push(menuId);
        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if (!children.TryGetValue(current, out var rows))
                continue;
            foreach (var row in rows)
            {
                result.Add(row);
                stack.Push(row.Id);
            }
        }

        return result;
    }

    /// <summary>
    /// 写入缺失的三种内置角色。
    /// </summary>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// super=超级用户，enduser=终端用户，guest=来宾用户。
    /// </remarks>
    private void EnsureBuiltinRoles(string userName)
    {
        var existing = _roleRepository.GetListAsync(x => true, true)
            .ConfigureAwait(false).GetAwaiter().GetResult()
            .Select(x => x.RoleCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtRole>();
        foreach (var item in TaktUserRoles.All)
        {
            if (existing.Contains(item.RoleCode))
                continue;
            insert.Add(new TaktSerialTxtRole
            {
                RoleCode = item.RoleCode,
                RoleName = item.RoleName,
                IsBuiltin = item.IsBuiltin,
                IsEnabled = item.IsEnabled,
                SortOrder = item.SortOrder,
                CreatedBy = TaktActor.Stamp(userName)
            });
        }

        if (insert.Count > 0)
            _roleRepository.CreateRangeAsync(insert).ConfigureAwait(false).GetAwaiter().GetResult();
    }
}
