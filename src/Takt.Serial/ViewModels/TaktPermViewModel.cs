// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktPermViewModel.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：系统用户、系统菜单、系统角色、用户角色与角色菜单管理。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.Services;
using Windows.Storage.Pickers;
using WinRT.Interop;
using Takt.Serial.Localization;
using Takt.Serial.Controls;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 身份认证。
/// </summary>
/// <remarks>
/// 系统菜单页签列出目录、菜单及其下全部权限标识。
/// </remarks>
public partial class TaktPermViewModel : ObservableObject
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        Formatting = Newtonsoft.Json.Formatting.Indented,
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        StringEscapeHandling = StringEscapeHandling.Default
    };

    private readonly ITaktSerialTxtMenuService _perm;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktSerialTxtUserService _users;
    private readonly ITaktSerialTxtRoleService _roles;
    private readonly ITaktSerialTxtUserRoleService _userRoles;
    private readonly ITaktSerialTxtRoleMenuService _grants;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktSerialTxtOperLogService _operLog;
    private readonly TaktRuntimeSettings _runtime;

    /// <summary>
    /// 用户分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtUserDto> Users { get; } = new();

    /// <summary>
    /// 角色分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtRoleDto> Roles { get; } = new();

    /// <summary>
    /// 权限信息分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtMenuDto> Catalog { get; } = new();

    /// <summary>
    /// 角色用户分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtUserRoleDto> UserRoles { get; } = new();

    /// <summary>
    /// 角色菜单分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtRoleMenuDto> Grants { get; } = new();

    /// <summary>
    /// 当前选中用户。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedUserCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedUserCommand))]
    public partial TaktSerialTxtUserDto? SelectedUser { get; set; }

    /// <summary>
    /// 用户表已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedUserCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedUserCommand))]
    public partial int UserSelectedCount { get; set; }

    /// <summary>
    /// 用户表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedUsers { get; set; } = new List<object>();

    /// <summary>
    /// 当前选中角色。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedRoleCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedRoleCommand))]
    public partial TaktSerialTxtRoleDto? SelectedRole { get; set; }

    /// <summary>
    /// 角色表已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedRoleCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedRoleCommand))]
    public partial int RoleSelectedCount { get; set; }

    /// <summary>
    /// 角色表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedRoles { get; set; } = new List<object>();

    /// <summary>
    /// 主表选中角色后同步子表角色菜单。
    /// </summary>
    /// <param name="value">
    /// 当前角色。
    /// </param>
    partial void OnSelectedRoleChanged(TaktSerialTxtRoleDto? value)
    {
        if (value is null)
            return;
        PickRole(value);
        OpenRoleGrants();
    }

    /// <summary>
    /// 当前选中权限。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedCatalogCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedCatalogCommand))]
    public partial TaktSerialTxtMenuDto? SelectedCatalog { get; set; }

    /// <summary>
    /// 权限表已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedCatalogCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedCatalogCommand))]
    public partial int CatalogSelectedCount { get; set; }

    /// <summary>
    /// 权限表已选行。
    /// </summary>
    /// <remarks>
    /// 默认用 List。WinUI 不能把 object[] 转成 SelectedItems 所需的 IVectorView。
    /// </remarks>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedCatalogs { get; set; } = new List<object>();

    /// <summary>
    /// 当前选中角色用户。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedUserRoleCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedUserRoleCommand))]
    public partial TaktSerialTxtUserRoleDto? SelectedUserRole { get; set; }

    /// <summary>
    /// 角色用户表已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedUserRoleCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedUserRoleCommand))]
    public partial int UserRoleSelectedCount { get; set; }

    /// <summary>
    /// 角色用户表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedUserRoles { get; set; } = new List<object>();

    /// <summary>
    /// 当前选中角色菜单。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedGrantCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedGrantCommand))]
    public partial TaktSerialTxtRoleMenuDto? SelectedGrant { get; set; }

    /// <summary>
    /// 角色菜单表已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedGrantCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedGrantCommand))]
    public partial int GrantSelectedCount { get; set; }

    /// <summary>
    /// 角色菜单表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedGrants { get; set; } = new List<object>();

    /// <summary>
    /// 用户下拉。
    /// </summary>
    public ObservableCollection<string> UserCodes { get; } = [];

    /// <summary>
    /// 角色编码下拉。
    /// </summary>
    /// <remarks>
    /// 来自角色表未删除行。
    /// </remarks>
    public ObservableCollection<string> RoleCodes { get; } = [];

    private List<TaktSerialTxtUserDto> _usersAll = [];
    private List<TaktSerialTxtRoleDto> _rolesAll = [];
    private List<TaktSerialTxtMenuDto> _catalogAll = [];
    private List<TaktSerialTxtMenuDto> _catalogMenus = [];
    private List<TaktSerialTxtUserRoleDto> _userRolesAll = [];
    private List<TaktSerialTxtRoleMenuDto> _grantsAll = [];

    /// <summary>
    /// 用户关键字。
    /// </summary>
    [ObservableProperty]
    public partial string UserKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 角色关键字。
    /// </summary>
    [ObservableProperty]
    public partial string RoleKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 权限信息关键字。
    /// </summary>
    [ObservableProperty]
    public partial string CatalogKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 角色用户关键字。
    /// </summary>
    [ObservableProperty]
    public partial string UserRoleKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 待分配角色的用户编码。
    /// </summary>
    [ObservableProperty]
    public partial string AssignUserName { get; set; } = string.Empty;

    /// <summary>
    /// 待分配的角色编码。
    /// </summary>
    [ObservableProperty]
    public partial string AssignRoleCode { get; set; } = TaktUserRoles.EndUser;

    /// <summary>
    /// 授予角色编码。
    /// </summary>
    [ObservableProperty]
    public partial string GrantRoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 授予权限编码。
    /// </summary>
    [ObservableProperty]
    public partial string GrantMenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否允许。
    /// </summary>
    [ObservableProperty]
    public partial bool GrantAllowed { get; set; } = true;

    /// <summary>
    /// 页内状态。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = "ui.text.afterlogginginloadsystemuserssystemroles.message";

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="users">
    /// 用户服务。
    /// </param>
    /// <param name="roles">
    /// 角色服务。
    /// </param>
    /// <param name="userRoles">
    /// 角色用户服务。
    /// </param>
    /// <param name="grants">
    /// 角色菜单服务。
    /// </param>
    /// <param name="perm">
    /// 权限服务。
    /// </param>
    /// <param name="rbac">
    /// RBAC 鉴权服务。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="operLog">
    /// 操作日志。
    /// </param>
    /// <param name="runtime">
    /// 运行时连接。
    /// </param>
    public TaktPermViewModel(
        ITaktSerialTxtMenuService perm,
        ITaktRbacService rbac,
        ITaktSerialTxtUserService users,
        ITaktSerialTxtRoleService roles,
        ITaktSerialTxtUserRoleService userRoles,
        ITaktSerialTxtRoleMenuService grants,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktSerialTxtOperLogService operLog,
        TaktRuntimeSettings runtime)
    {
        _perm = perm;
        _rbac = rbac;
        _users = users;
        _roles = roles;
        _userRoles = userRoles;
        _grants = grants;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _operLog = operLog;
        _runtime = runtime;
        AssignUserName = rbac.CurrentUser;
        GrantRoleCode = TaktStringHelper.IsNullOrWhiteSpace(rbac.CurrentRoleCode)
            ? TaktUserRoles.Super
            : rbac.CurrentRoleCode;
        AssignRoleCode = GrantRoleCode;
    }

    /// <summary>
    /// 进入页面时加载。
    /// </summary>
    /// <returns>
    /// 五张权限表加载完成任务。
    /// </returns>
    public async Task EnsureLoadedAsync()
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(AssignUserName))
            AssignUserName = _rbac.CurrentUser;
        if (TaktStringHelper.IsNullOrWhiteSpace(GrantRoleCode))
            GrantRoleCode = TaktStringHelper.IsNullOrWhiteSpace(_rbac.CurrentRoleCode)
                ? TaktUserRoles.Super
                : _rbac.CurrentRoleCode;
        await ReloadCoreAsync();
    }

    /// <summary>
    /// 刷新五张权限表。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReload))]
    private void Reload()
    {
        if (!HasAny(
                TaktPermCodes.ActionUserReload,
                TaktPermCodes.ActionMenuReload,
                TaktPermCodes.ActionRoleReload,
                TaktPermCodes.ActionUserRoleReload,
                TaktPermCodes.ActionRoleMenuReload))
        {
            StatusText = "ui.text.insufficientperms.message";
            return;
        }

        _ = ReloadCoreAsync();
    }

    /// <summary>
    /// 加载五张权限表，不校验刷新按钮权限。
    /// </summary>
    /// <remarks>
    /// 首次进入页面由菜单权限打开后加载数据；保存后回刷也不走刷新按钮权限。各页签刷新按钮分别校验对应刷新权限标识。
    /// </remarks>
    /// <returns>
    /// 加载完成任务。
    /// </returns>
    private async Task ReloadCoreAsync()
    {
        try
        {
            _usersAll = [.. (await _users.GetSerialTxtUserListAsync(new TaktSerialTxtUserQueryDto { PageSize = 0 })).Items];
            _rolesAll = [.. (await _roles.GetSerialTxtRoleListAsync(new TaktSerialTxtRoleQueryDto { PageSize = 0 })).Items];
            _catalogAll = [.. (await _perm.GetSerialTxtMenuListAsync(new TaktSerialTxtMenuQueryDto { PageSize = 0 })).Items];
            foreach (var row in _catalogAll)
                row.DisplayName = row.MenuName;
            _catalogMenus = [.. _catalogAll];
            _userRolesAll = [.. (await _userRoles.GetSerialTxtUserRoleListAsync(new TaktSerialTxtUserRoleQueryDto { PageSize = 0 })).Items];
            _grantsAll = [.. (await _grants.GetSerialTxtRoleMenuListAsync(new TaktSerialTxtRoleMenuQueryDto { PageSize = 0 })).Items];
            UserCodes.Clear();
            foreach (var user in _usersAll.Where(x => x.IsEnabled != 0))
                UserCodes.Add(user.UserCode);
            RoleCodes.Clear();
            foreach (var role in _rolesAll.Where(x => x.IsEnabled != 0))
                RoleCodes.Add(role.RoleCode);
            ApplyUserFilter();
            ApplyRoleFilter();
            ApplyCatalogFilter();
            UserRoles.SetItems(_userRolesAll);
            Grants.SetItems(_grantsAll);
            SelectedUser = null;
            SelectedRole = null;
            SelectedCatalog = null;
            SelectedUserRole = null;
            SelectedGrant = null;
            StatusText = "ui.text.userloaded.message" + Users.Count + "ui.text.striprole.fragment" + Roles.Count + "ui.text.articleauthority.fragment" + Catalog.Count
                + "ui.text.baruserrole.fragment" + UserRoles.Count + "ui.text.articleroleperms.fragment" + Grants.Count + "ui.text.article.fragment";
            _appStatus.Set("ui.text.permshavebeenrefreshed.message", StatusText);
        }
        catch (Exception ex)
        {
            StatusText = "ui.text.failedtoloadperms.error" + ex.Message;
            _appStatus.Set("ui.text.failedtoloadsystemmenus.error", StatusText);
        }
    }

    /// <summary>
    /// 查询用户。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryUser))]
    private void QueryUsers()
    {
        if (!TryDemandQuery(TaktPermCodes.ActionUserQuery))
            return;
        ApplyUserFilter();
    }

    /// <summary>
    /// 查询角色。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryRole))]
    private void QueryRoles()
    {
        if (!TryDemandQuery(TaktPermCodes.ActionRoleQuery))
            return;
        ApplyRoleFilter();
    }

    /// <summary>
    /// 查询权限信息。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryMenu))]
    private void QueryCatalog()
    {
        if (!TryDemandQuery(TaktPermCodes.ActionMenuQuery))
            return;
        ApplyCatalogFilter();
    }

    /// <summary>
    /// 查询角色用户。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryUserRole))]
    private void QueryUserRoles()
    {
        if (!TryDemandQuery(TaktPermCodes.ActionUserRoleQuery))
            return;
        ApplyUserRoleFilter();
    }

    /// <summary>
    /// 查询角色菜单。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryRoleMenu))]
    private void QueryGrants()
    {
        if (!TryDemandQuery(TaktPermCodes.ActionRoleMenuQuery))
            return;
        ApplyGrantFilter();
    }

    /// <summary>
    /// 清空用户关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetUser))]
    private void ResetUsers()
    {
        if (!TryDemandReset(TaktPermCodes.ActionUserReset))
            return;
        UserKeyword = string.Empty;
        ApplyUserFilter();
    }

    /// <summary>
    /// 清空角色关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetRole))]
    private void ResetRoles()
    {
        if (!TryDemandReset(TaktPermCodes.ActionRoleReset))
            return;
        RoleKeyword = string.Empty;
        ApplyRoleFilter();
    }

    /// <summary>
    /// 清空权限关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetMenu))]
    private void ResetCatalog()
    {
        if (!TryDemandReset(TaktPermCodes.ActionMenuReset))
            return;
        CatalogKeyword = string.Empty;
        ApplyCatalogFilter();
    }

    /// <summary>
    /// 清空角色用户关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetUserRole))]
    private void ResetUserRoles()
    {
        if (!TryDemandReset(TaktPermCodes.ActionUserRoleReset))
            return;
        UserRoleKeyword = string.Empty;
        ApplyUserRoleFilter();
    }

    /// <summary>
    /// 清空角色菜单查询条件并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetRoleMenu))]
    private void ResetGrants()
    {
        if (!TryDemandReset(TaktPermCodes.ActionRoleMenuReset))
            return;
        GrantMenuCode = string.Empty;
        GrantAllowed = true;
        ApplyGrantFilter();
    }

    /// <summary>
    /// 校验查询权限。
    /// </summary>
    /// <param name="permCode">
    /// 查询权限编码。
    /// </param>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool TryDemandQuery(string permCode)
    {
        if (_rbac.TryDemand(permCode, out var deny))
            return true;
        StatusText = deny;
        return false;
    }

    /// <summary>
    /// 校验重置权限。
    /// </summary>
    /// <param name="permCode">
    /// 重置权限编码。
    /// </param>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool TryDemandReset(string permCode)
    {
        if (_rbac.TryDemand(permCode, out var deny))
            return true;
        StatusText = deny;
        return false;
    }

    /// <summary>
    /// 是否具备任一权限标识。
    /// </summary>
    /// <param name="permCodes">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 任一编码已授予时为 true。
    /// </returns>
    private bool HasAny(params string[] permCodes)
        => permCodes.Any(_rbac.Has);

    /// <summary>
    /// 是否可查询系统用户。
    /// </summary>
    /// <returns>
    /// 具备系统用户查询权限时为 true。
    /// </returns>
    private bool CanQueryUser() => _rbac.Has(TaktPermCodes.ActionUserQuery);

    /// <summary>
    /// 是否可查询系统菜单。
    /// </summary>
    /// <returns>
    /// 具备系统菜单查询权限时为 true。
    /// </returns>
    private bool CanQueryMenu() => _rbac.Has(TaktPermCodes.ActionMenuQuery);

    /// <summary>
    /// 是否可查询系统角色。
    /// </summary>
    /// <returns>
    /// 具备系统角色查询权限时为 true。
    /// </returns>
    private bool CanQueryRole() => _rbac.Has(TaktPermCodes.ActionRoleQuery);

    /// <summary>
    /// 是否可查询用户角色。
    /// </summary>
    /// <returns>
    /// 具备用户角色查询权限时为 true。
    /// </returns>
    private bool CanQueryUserRole() => _rbac.Has(TaktPermCodes.ActionUserRoleQuery);

    /// <summary>
    /// 是否可查询角色菜单。
    /// </summary>
    /// <returns>
    /// 具备角色菜单查询权限时为 true。
    /// </returns>
    private bool CanQueryRoleMenu() => _rbac.Has(TaktPermCodes.ActionRoleMenuQuery);

    /// <summary>
    /// 是否可重置系统用户。
    /// </summary>
    /// <returns>
    /// 具备系统用户重置权限时为 true。
    /// </returns>
    private bool CanResetUser() => _rbac.Has(TaktPermCodes.ActionUserReset);

    /// <summary>
    /// 是否可重置系统菜单。
    /// </summary>
    /// <returns>
    /// 具备系统菜单重置权限时为 true。
    /// </returns>
    private bool CanResetMenu() => _rbac.Has(TaktPermCodes.ActionMenuReset);

    /// <summary>
    /// 是否可重置系统角色。
    /// </summary>
    /// <returns>
    /// 具备系统角色重置权限时为 true。
    /// </returns>
    private bool CanResetRole() => _rbac.Has(TaktPermCodes.ActionRoleReset);

    /// <summary>
    /// 是否可重置用户角色。
    /// </summary>
    /// <returns>
    /// 具备用户角色重置权限时为 true。
    /// </returns>
    private bool CanResetUserRole() => _rbac.Has(TaktPermCodes.ActionUserRoleReset);

    /// <summary>
    /// 是否可重置角色菜单。
    /// </summary>
    /// <returns>
    /// 具备角色菜单重置权限时为 true。
    /// </returns>
    private bool CanResetRoleMenu() => _rbac.Has(TaktPermCodes.ActionRoleMenuReset);

    /// <summary>
    /// 是否可刷新身份认证页。
    /// </summary>
    /// <returns>
    /// 具备任一页签刷新权限时为 true。
    /// </returns>
    private bool CanReload() => HasAny(
        TaktPermCodes.ActionUserReload,
        TaktPermCodes.ActionMenuReload,
        TaktPermCodes.ActionRoleReload,
        TaktPermCodes.ActionUserRoleReload,
        TaktPermCodes.ActionRoleMenuReload);

    /// <summary>
    /// 是否可新增系统用户。
    /// </summary>
    /// <returns>
    /// 具备系统用户新增权限时为 true。
    /// </returns>
    private bool CanCreateUser() => _rbac.Has(TaktPermCodes.ActionUserCreate);

    /// <summary>
    /// 是否可导入系统用户。
    /// </summary>
    /// <returns>
    /// 具备系统用户导入权限时为 true。
    /// </returns>
    private bool CanImportUser() => _rbac.Has(TaktPermCodes.ActionUserImport);

    /// <summary>
    /// 是否可导出系统用户。
    /// </summary>
    /// <returns>
    /// 具备系统用户导出权限时为 true。
    /// </returns>
    private bool CanExportUser() => _rbac.Has(TaktPermCodes.ActionUserExport);

    /// <summary>
    /// 是否可新增系统角色。
    /// </summary>
    /// <returns>
    /// 具备系统角色新增权限时为 true。
    /// </returns>
    private bool CanCreateRole() => _rbac.Has(TaktPermCodes.ActionRoleCreate);

    /// <summary>
    /// 是否可导入系统角色。
    /// </summary>
    /// <returns>
    /// 具备系统角色导入权限时为 true。
    /// </returns>
    private bool CanImportRole() => _rbac.Has(TaktPermCodes.ActionRoleImport);

    /// <summary>
    /// 是否可导出系统角色。
    /// </summary>
    /// <returns>
    /// 具备系统角色导出权限时为 true。
    /// </returns>
    private bool CanExportRole() => _rbac.Has(TaktPermCodes.ActionRoleExport);

    /// <summary>
    /// 是否可新增系统菜单。
    /// </summary>
    /// <returns>
    /// 具备系统菜单新增权限时为 true。
    /// </returns>
    private bool CanCreateMenu() => _rbac.Has(TaktPermCodes.ActionMenuCreate);

    /// <summary>
    /// 是否可导入系统菜单。
    /// </summary>
    /// <returns>
    /// 具备系统菜单导入权限时为 true。
    /// </returns>
    private bool CanImportMenu() => _rbac.Has(TaktPermCodes.ActionMenuImport);

    /// <summary>
    /// 是否可导出系统菜单。
    /// </summary>
    /// <returns>
    /// 具备系统菜单导出权限时为 true。
    /// </returns>
    private bool CanExportMenu() => _rbac.Has(TaktPermCodes.ActionMenuExport);

    /// <summary>
    /// 是否可新增用户角色。
    /// </summary>
    /// <returns>
    /// 具备用户角色新增权限时为 true。
    /// </returns>
    private bool CanCreateUserRole() => _rbac.Has(TaktPermCodes.ActionUserRoleCreate);

    /// <summary>
    /// 是否可导入用户角色。
    /// </summary>
    /// <returns>
    /// 具备用户角色导入权限时为 true。
    /// </returns>
    private bool CanImportUserRole() => _rbac.Has(TaktPermCodes.ActionUserRoleImport);

    /// <summary>
    /// 是否可导出用户角色。
    /// </summary>
    /// <returns>
    /// 具备用户角色导出权限时为 true。
    /// </returns>
    private bool CanExportUserRole() => _rbac.Has(TaktPermCodes.ActionUserRoleExport);

    /// <summary>
    /// 是否可新增角色菜单。
    /// </summary>
    /// <returns>
    /// 具备角色菜单新增权限时为 true。
    /// </returns>
    private bool CanCreateRoleMenu() => _rbac.Has(TaktPermCodes.ActionRoleMenuCreate);

    /// <summary>
    /// 是否可导入角色菜单。
    /// </summary>
    /// <returns>
    /// 具备角色菜单导入权限时为 true。
    /// </returns>
    private bool CanImportRoleMenu() => _rbac.Has(TaktPermCodes.ActionRoleMenuImport);

    /// <summary>
    /// 是否可导出角色菜单。
    /// </summary>
    /// <returns>
    /// 具备角色菜单导出权限时为 true。
    /// </returns>
    private bool CanExportRoleMenu() => _rbac.Has(TaktPermCodes.ActionRoleMenuExport);

    /// <summary>
    /// 是否可编辑选中用户。
    /// </summary>
    /// <returns>
    /// 已选中且具备系统用户更新权限时为 true。
    /// </returns>
    private bool CanEditUser() => SelectedUser is not null && UserSelectedCount == 1 && _rbac.Has(TaktPermCodes.ActionUserUpdate);

    /// <summary>
    /// 是否可删除选中用户。
    /// </summary>
    /// <returns>
    /// 已选中且具备系统用户删除权限时为 true。
    /// </returns>
    private bool CanDeleteUser() => UserSelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionUserDelete);

    /// <summary>
    /// 是否可编辑选中角色。
    /// </summary>
    /// <returns>
    /// 已选中且具备系统角色更新权限时为 true。
    /// </returns>
    private bool CanEditRole() => SelectedRole is not null && RoleSelectedCount == 1 && _rbac.Has(TaktPermCodes.ActionRoleUpdate);

    /// <summary>
    /// 是否可删除选中角色。
    /// </summary>
    /// <returns>
    /// 已选中且具备系统角色删除权限时为 true。
    /// </returns>
    private bool CanDeleteRole() => RoleSelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionRoleDelete);

    /// <summary>
    /// 是否可编辑选中权限。
    /// </summary>
    /// <returns>
    /// 已选中且具备系统菜单更新权限时为 true。
    /// </returns>
    private bool CanEditCatalog() => SelectedCatalog is not null && CatalogSelectedCount == 1 && _rbac.Has(TaktPermCodes.ActionMenuUpdate);

    /// <summary>
    /// 是否可删除选中权限。
    /// </summary>
    /// <returns>
    /// 已选中且具备系统菜单删除权限时为 true。
    /// </returns>
    private bool CanDeleteCatalog() => CatalogSelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionMenuDelete);

    /// <summary>
    /// 是否可编辑选中角色用户。
    /// </summary>
    /// <returns>
    /// 已选中且具备用户角色更新权限时为 true。
    /// </returns>
    private bool CanEditUserRole() => SelectedUserRole is not null && UserRoleSelectedCount == 1 && _rbac.Has(TaktPermCodes.ActionUserRoleUpdate);

    /// <summary>
    /// 是否可删除选中角色用户。
    /// </summary>
    /// <returns>
    /// 已选中且具备用户角色删除权限时为 true。
    /// </returns>
    private bool CanDeleteUserRole() => UserRoleSelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionUserRoleDelete);

    /// <summary>
    /// 是否可编辑选中角色菜单。
    /// </summary>
    /// <returns>
    /// 已选中且具备角色菜单更新权限时为 true。
    /// </returns>
    private bool CanEditGrant() => SelectedGrant is not null && GrantSelectedCount == 1 && _rbac.Has(TaktPermCodes.ActionRoleMenuUpdate);

    /// <summary>
    /// 是否可删除选中角色菜单。
    /// </summary>
    /// <returns>
    /// 已选中且具备角色菜单删除权限时为 true。
    /// </returns>
    private bool CanDeleteGrant() => GrantSelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionRoleMenuDelete);

    /// <summary>
    /// 选用权限信息权限编码。
    /// </summary>
    /// <param name="row">
    /// 权限信息行。
    /// </param>
    public void PickCatalog(TaktSerialTxtMenuDto row)
    {
        GrantMenuCode = row.MenuCode;
        StatusText = "ui.text.permissioncodeselected.message" + row.MenuCode;
    }

    /// <summary>
    /// 选用用户并载入其角色。
    /// </summary>
    /// <param name="row">
    /// 用户行。
    /// </param>
    public void PickUser(TaktSerialTxtUserDto row)
    {
        AssignUserName = row.UserCode;
        var link = _userRolesAll.FirstOrDefault(x =>
            string.Equals(x.UserCode, row.UserCode, StringComparison.OrdinalIgnoreCase));
        AssignRoleCode = link is null || TaktStringHelper.IsNullOrWhiteSpace(link.RoleCode)
            ? TaktUserRoles.EndUser
            : link.RoleCode.Trim();
        StatusText = "ui.text.selectedusers.message" + row.UserCode + " / " + AssignRoleCode;
    }

    /// <summary>
    /// 选用角色并载入角色菜单。
    /// </summary>
    /// <param name="row">
    /// 角色行。
    /// </param>
    public void PickRole(TaktSerialTxtRoleDto row)
    {
        GrantRoleCode = row.RoleCode;
        AssignRoleCode = row.RoleCode;
        StatusText = "ui.text.selectedrole.message" + row.RoleCode + " / " + row.RoleName;
    }

    /// <summary>
    /// 按当前角色过滤角色菜单。
    /// </summary>
    public void OpenRoleGrants()
    {
        if (!TryDemandQuery(TaktPermCodes.ActionRoleMenuQuery))
            return;
        ApplyGrantFilter();
    }

    /// <summary>
    /// 载入一条角色菜单。
    /// </summary>
    /// <param name="row">
    /// 角色菜单行。
    /// </param>
    public void EditGrant(TaktSerialTxtRoleMenuDto row)
    {
        GrantRoleCode = row.RoleCode;
        GrantMenuCode = row.MenuCode;
        GrantAllowed = row.IsGranted != 0;
        StatusText = "ui.text.loadedroleperms.message" + row.RoleName + " / " + row.MenuCode;
    }

    /// <summary>
    /// 编辑用户并弹出录入窗。
    /// </summary>
    /// <param name="row">
    /// 用户行。
    /// </param>
    public async Task EditUserAsync(TaktSerialTxtUserDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionUserUpdate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.edituser.message",
            [
                new TaktDialogField("ui.text.usercode.label", row.UserCode, true),
                new TaktDialogField("ui.text.username.label", row.UserName, false, true),
                new TaktDialogField("ui.text.nickname.label", row.NickName, false, true),
                new TaktDialogField("ui.text.email.label", row.Email, false, true),
                new TaktDialogField("ui.text.usertype.label", TaktUserRoles.DisplayName(row.UserType), false, true, TaktUserRoles.UserTypeNames),
                new TaktDialogField("ui.text.avatar.label", row.Avatar, isAvatar: true),
                new TaktDialogField("ui.text.enabled.label", row.IsEnabled.ToString(), false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.sequencenumber.label", row.SortOrder.ToString(), pattern: TaktSortOrder.Pattern),
                new TaktDialogField("ui.text.builtin.label", row.IsBuiltin.ToString(), true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.extfield.label", row.ExtField ?? string.Empty),
                new TaktDialogField("ui.text.remark.label", row.Remark ?? string.Empty)
            ]);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { id = row.Id, userName = row.UserCode, displayName = values[1], userType = values[4], avatar = values[5], isEnabled = values[6] };
        try
        {
            _users.UpdateSerialTxtUserAsync(new TaktSerialTxtUserUpdateDto { Id = row.Id, UserCode = row.UserCode, UserName = values[1], NickName = values[2], Email = values[3], UserType = values[4], Avatar = values[5], IsEnabled = ParseFlag(values[6], "ui.text.enabled.label"), SortOrder = TaktSortOrder.Parse(values[7]), ExtField = values[9], Remark = values[10] }).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.savedusers.message" + row.UserCode;
            WritePermLog("EditUser", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("EditUser", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtosaveuser.error", ex.Message);
        }
    }

    /// <summary>
    /// 删除用户并弹出确认窗。
    /// </summary>
    /// <param name="row">
    /// 用户行。
    /// </param>
    public async Task DeleteUserAsync(TaktSerialTxtUserDto row)
        => await DeleteUsersAsync([row]);

    /// <summary>
    /// 删除已选用户并弹出确认窗。
    /// </summary>
    /// <param name="rows">
    /// 已选用户。
    /// </param>
    public async Task DeleteUsersAsync(IReadOnlyList<TaktSerialTxtUserDto> rows)
    {
        if (rows.Count == 0)
            return;
        if (!await TryDemandAsync(TaktPermCodes.ActionUserDelete))
            return;

        var confirm = rows.Count == 1
            ? "ui.text.confirmuserdeletion.confirm" + rows[0].UserName + " ？"
            : "ui.text.confirmdeleteselected.confirm" + rows.Count + "ui.text.userrecordsirreversible.fragment";
        if (!await _dialogs.ConfirmAsync("ui.text.deleteuser.message", confirm))
            return;

        var sw = Stopwatch.StartNew();
        var request = new { ids = rows.Select(x => x.Id).ToArray(), userNames = rows.Select(x => x.UserCode).ToArray() };
        try
        {
            foreach (var row in rows)
                _users.DeleteSerialTxtUserAsync(row.Id).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = rows.Count == 1 ? "ui.text.deleteduser.message" + rows[0].UserName : "ui.text.deletedrecords.message" + rows.Count + "ui.text.userrecords.fragment";
            WritePermLog("DeleteUser", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("DeleteUser", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtodeleteuser.error", ex.Message);
        }
    }

    /// <summary>
    /// 为用户分配角色并弹出穿梭框。
    /// </summary>
    /// <param name="row">
    /// 用户行。
    /// </param>
    public async Task AssignUserRoleAsync(TaktSerialTxtUserDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionUserRoleAssign))
            return;

        var selected = _userRolesAll
            .Where(x => string.Equals(x.UserCode, row.UserCode, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.RoleCode.Trim())
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var items = _rolesAll
            .Where(x => x.IsEnabled != 0 || selected.Contains(x.RoleCode, StringComparer.OrdinalIgnoreCase))
            .Select(x => new TaktTransferItem(x.RoleCode, TaktLocalizer.T(x.RoleName) + " (" + x.RoleCode + ")"))
            .ToList();
        var values = await _dialogs.PromptTransferAsync("ui.text.assignroles.message", row.UserCode, items, selected, true);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { userName = row.UserCode, roleCodes = values };
        try
        {
            _userRoles.ReplaceSerialTxtUserRoleByUserAsync(row.UserCode, values).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.assignedroles.message" + row.UserCode + " / " + string.Join(", ", values);
            WritePermLog("AssignUserRole", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("AssignUserRole", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtoassignrole.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑角色并弹出录入窗。
    /// </summary>
    /// <param name="row">
    /// 角色行。
    /// </param>
    public async Task EditRoleAsync(TaktSerialTxtRoleDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionRoleUpdate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.editrole.message",
            [
                new TaktDialogField("ui.text.rolecode.label", row.RoleCode, true),
                new TaktDialogField("ui.text.charactername.label", row.RoleName, false, true),
                new TaktDialogField("ui.text.enabled.label", row.IsEnabled.ToString(), false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.sequencenumber.label", row.SortOrder.ToString(), pattern: TaktSortOrder.Pattern),
                new TaktDialogField("ui.text.builtin.label", row.IsBuiltin.ToString(), true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.extfield.label", row.ExtField ?? string.Empty),
                new TaktDialogField("ui.text.remark.label", row.Remark ?? string.Empty)
            ]);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { id = row.Id, roleCode = row.RoleCode, roleName = values[1], isEnabled = values[2] };
        try
        {
            _roles.UpdateSerialTxtRoleAsync(new TaktSerialTxtRoleUpdateDto { Id = row.Id, RoleCode = row.RoleCode, RoleName = values[1], IsEnabled = ParseFlag(values[2], "ui.text.enabled.label"), SortOrder = TaktSortOrder.Parse(values[3]), ExtField = values[5], Remark = values[6] }).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.savedcharacters.message" + row.RoleCode;
            WritePermLog("EditRole", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("EditRole", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtosavecharacter.error", ex.Message);
        }
    }

    /// <summary>
    /// 删除角色并弹出确认窗。
    /// </summary>
    /// <param name="row">
    /// 角色行。
    /// </param>
    public async Task DeleteRoleAsync(TaktSerialTxtRoleDto row)
        => await DeleteRolesAsync([row]);

    /// <summary>
    /// 删除已选角色并弹出确认窗。
    /// </summary>
    /// <param name="rows">
    /// 已选角色。
    /// </param>
    public async Task DeleteRolesAsync(IReadOnlyList<TaktSerialTxtRoleDto> rows)
    {
        if (rows.Count == 0)
            return;
        if (!await TryDemandAsync(TaktPermCodes.ActionRoleDelete))
            return;

        var confirm = rows.Count == 1
            ? "ui.text.confirmroledeletion.confirm" + rows[0].RoleCode + " ？"
            : "ui.text.confirmdeleteselected.confirm" + rows.Count + "ui.text.rolerecordsirreversible.fragment";
        if (!await _dialogs.ConfirmAsync("ui.text.deleterole.message", confirm))
            return;

        var sw = Stopwatch.StartNew();
        var request = new { ids = rows.Select(x => x.Id).ToArray(), roleCodes = rows.Select(x => x.RoleCode).ToArray() };
        try
        {
            foreach (var row in rows)
                _roles.DeleteSerialTxtRoleAsync(row.Id).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = rows.Count == 1 ? "ui.text.deletedrole.message" + rows[0].RoleCode : "ui.text.deletedrecords.message" + rows.Count + "ui.text.rolerecords.fragment";
            WritePermLog("DeleteRole", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("DeleteRole", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtodeleterole.error", ex.Message);
        }
    }

    /// <summary>
    /// 为角色分配用户并弹出穿梭框。
    /// </summary>
    /// <param name="row">
    /// 角色行。
    /// </param>
    public async Task AssignRoleUserAsync(TaktSerialTxtRoleDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionUserRoleAssign))
            return;

        var selected = _userRolesAll
            .Where(x => string.Equals(x.RoleCode, row.RoleCode, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.UserCode.Trim())
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var items = _usersAll
            .Where(x => x.IsEnabled != 0 || selected.Contains(x.UserCode, StringComparer.OrdinalIgnoreCase))
            .Select(x => new TaktTransferItem(x.UserCode, x.UserName + " (" + x.UserCode + ")"))
            .ToList();
        var values = await _dialogs.PromptTransferAsync("ui.text.assignusers.message", row.RoleCode, items, selected);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { roleCode = row.RoleCode, userNames = values };
        try
        {
            _userRoles.ReplaceSerialTxtUserRoleByRoleAsync(row.RoleCode, values).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.assignedusers.message" + row.RoleCode + " / " + string.Join(", ", values);
            WritePermLog("AssignRoleUser", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("AssignRoleUser", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtoassignuser.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑权限并弹出录入窗。
    /// </summary>
    /// <param name="row">
    /// 权限行。
    /// </param>
    public async Task EditCatalogAsync(TaktSerialTxtMenuDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionMenuUpdate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.editperms.message",
            [
                new TaktDialogField("ui.text.menucode.label", row.MenuCode, true),
                new TaktDialogField("ui.text.menuname.label", row.MenuName, false, true),
                new TaktDialogField("ui.text.menutype.label", TaktMenuTypes.DisplayName(row.MenuType), false, true, TaktMenuTypes.Names),
                new TaktDialogField("ui.text.permissionencoding.label", row.Permission, false, true),
                new TaktDialogField("ui.text.parentid.label", row.ParentId.ToString()),
                new TaktDialogField("ui.text.enabled.label", row.IsEnabled.ToString(), false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.i18nkey.label", row.I18nKey ?? string.Empty),
                new TaktDialogField("ui.text.menuicon.label", row.Icon ?? string.Empty),
                new TaktDialogField("ui.text.routepath.label", row.RoutePath ?? string.Empty),
                new TaktDialogField("ui.text.sequencenumber.label", row.SortOrder.ToString(), pattern: TaktSortOrder.Pattern),
                new TaktDialogField("ui.text.menulevel.label", row.MenuLevel.ToString(), true),
                new TaktDialogField("ui.text.menupath.label", row.MenuPath ?? string.Empty, true),
                new TaktDialogField("ui.text.isleaf.label", row.IsLeaf.ToString(), true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.isvisible.label", row.IsVisible.ToString(), false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.builtin.label", row.IsBuiltin.ToString(), true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.extfield.label", row.ExtField ?? string.Empty),
                new TaktDialogField("ui.text.remark.label", row.Remark ?? string.Empty)
            ]);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { id = row.Id, menuCode = row.MenuCode, menuName = values[1], menuType = values[2], permission = values[3], parentId = values[4], isEnabled = values[5] };
        try
        {
            _perm.UpdateSerialTxtMenuAsync(new TaktSerialTxtMenuUpdateDto { Id = row.Id, MenuCode = row.MenuCode, MenuName = values[1], MenuType = values[2], Permission = values[3], ParentId = ParseParentId(values[4]), IsEnabled = ParseFlag(values[5], "ui.text.enabled.label"), I18nKey = values[6], Icon = values[7], RoutePath = values[8], SortOrder = TaktSortOrder.Parse(values[9]), IsVisible = ParseFlag(values[13], "ui.text.isvisible.label"), ExtField = values[15], Remark = values[16] }).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.savedperms.message" + row.MenuCode;
            WritePermLog("EditCatalog", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("EditCatalog", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtosaveperms.error", ex.Message);
        }
    }

    /// <summary>
    /// 删除权限并弹出确认窗。
    /// </summary>
    /// <param name="row">
    /// 权限行。
    /// </param>
    public async Task DeleteCatalogAsync(TaktSerialTxtMenuDto row)
        => await DeleteCatalogsAsync([row]);

    /// <summary>
    /// 删除已选权限并弹出确认窗。
    /// </summary>
    /// <param name="rows">
    /// 已选权限。
    /// </param>
    public async Task DeleteCatalogsAsync(IReadOnlyList<TaktSerialTxtMenuDto> rows)
    {
        if (rows.Count == 0)
            return;
        if (!await TryDemandAsync(TaktPermCodes.ActionMenuDelete))
            return;

        var confirm = rows.Count == 1
            ? "ui.text.confirmdeletepermission.confirm" + rows[0].MenuCode + " ？"
            : "ui.text.confirmdeleteselected.confirm" + rows.Count + "ui.text.permrecordsirreversible.fragment";
        if (!await _dialogs.ConfirmAsync("ui.text.deleteperms.message", confirm))
            return;

        var sw = Stopwatch.StartNew();
        var request = new { ids = rows.Select(x => x.Id).ToArray(), permCodes = rows.Select(x => x.MenuCode).ToArray() };
        try
        {
            foreach (var row in rows)
                _perm.DeleteSerialTxtMenuAsync(row.Id).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = rows.Count == 1 ? "ui.text.permsremoved.message" + rows[0].MenuCode : "ui.text.deletedrecords.message" + rows.Count + "ui.text.permrecords.fragment";
            WritePermLog("DeleteCatalog", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("DeleteCatalog", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtodeletepermission.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑角色菜单并弹出录入窗。
    /// </summary>
    /// <param name="row">
    /// 角色菜单行。
    /// </param>
    public async Task EditGrantAsync(TaktSerialTxtRoleMenuDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionRoleMenuUpdate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.editroleperms.message",
            [
                new TaktDialogField("ui.text.rolecode.label", row.RoleCode, true),
                new TaktDialogField("ui.text.menucode.label", row.MenuCode, true),
                new TaktDialogField("ui.text.allow.label", row.IsGranted.ToString(), false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.extfield.label", row.ExtField ?? string.Empty),
                new TaktDialogField("ui.text.remark.label", row.Remark ?? string.Empty)
            ]);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { roleCode = row.RoleCode, permCode = row.MenuCode, allowed = values[2] };
        try
        {
            _grants.UpdateSerialTxtRoleMenuAsync(new TaktSerialTxtRoleMenuUpdateDto { Id = row.Id, RoleCode = row.RoleCode, MenuCode = row.MenuCode, IsGranted = ParseFlag(values[2], "允许"), ExtField = values[3], Remark = values[4] }).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.savedroleperms.message" + row.RoleCode + " / " + row.MenuCode;
            WritePermLog("EditGrant", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("EditGrant", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtosaveroleperms.error", ex.Message);
        }
    }

    /// <summary>
    /// 删除角色菜单并弹出确认窗。
    /// </summary>
    /// <param name="row">
    /// 角色菜单行。
    /// </param>
    public async Task DeleteGrantAsync(TaktSerialTxtRoleMenuDto row)
        => await DeleteGrantsAsync([row]);

    /// <summary>
    /// 删除已选角色菜单并弹出确认窗。
    /// </summary>
    /// <param name="rows">
    /// 已选角色菜单。
    /// </param>
    public async Task DeleteGrantsAsync(IReadOnlyList<TaktSerialTxtRoleMenuDto> rows)
    {
        if (rows.Count == 0)
            return;
        if (!await TryDemandAsync(TaktPermCodes.ActionRoleMenuDelete))
            return;

        var confirm = rows.Count == 1
            ? "ui.text.confirmtodeleteroleperms.confirm" + rows[0].RoleCode + " / " + rows[0].MenuCode + " ？"
            : "ui.text.confirmdeleteselected.confirm" + rows.Count + "ui.text.grantrecordsirreversible.fragment";
        if (!await _dialogs.ConfirmAsync("ui.text.removeroleperms.message", confirm))
            return;

        var sw = Stopwatch.StartNew();
        var request = new { ids = rows.Select(x => x.Id).ToArray() };
        try
        {
            foreach (var row in rows)
                _grants.DeleteSerialTxtRoleMenuAsync(row.Id).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = rows.Count == 1
                ? "ui.text.rolepermsremoved.message" + rows[0].RoleCode + " / " + rows[0].MenuCode
                : "ui.text.deletedrecords.message" + rows.Count + "ui.text.grantrecords.fragment";
            WritePermLog("DeleteGrant", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("DeleteGrant", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtodeleteroleperms.error", ex.Message);
        }
    }

    /// <summary>
    /// 为角色分配权限并弹出穿梭框。
    /// </summary>
    /// <param name="row">
    /// 角色菜单行。
    /// </param>
    public async Task AssignGrantAsync(TaktSerialTxtRoleMenuDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionRoleMenuGrant))
            return;

        var selected = _grantsAll
            .Where(x => string.Equals(x.RoleCode, row.RoleCode, StringComparison.OrdinalIgnoreCase) && x.IsGranted != 0)
            .Select(x => x.MenuCode.Trim())
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var items = _catalogMenus
            .Where(x => x.IsEnabled != 0 || selected.Contains(x.MenuCode, StringComparer.OrdinalIgnoreCase))
            .Select(x => new TaktTransferItem(x.MenuCode, TaktLocalizer.T(string.IsNullOrWhiteSpace(x.I18nKey) ? x.MenuName : x.I18nKey) + " (" + x.MenuCode + ")"))
            .ToList();
        foreach (var code in selected)
        {
            if (items.Any(x => string.Equals(x.Key, code, StringComparison.OrdinalIgnoreCase)))
                continue;
            items.Add(new TaktTransferItem(code, code));
        }

        var values = await _dialogs.PromptTransferAsync("ui.text.assignperms.message", row.RoleCode, items, selected);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { roleCode = row.RoleCode, permCodes = values };
        try
        {
            _grants.ReplaceSerialTxtRoleMenuByRoleAsync(row.RoleCode, values).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.assignedperms.message" + row.RoleCode + " / " + string.Join(", ", values);
            WritePermLog("AssignGrant", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("AssignGrant", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtoassignperms.error", ex.Message);
        }
    }

    /// <summary>
    /// 校验指定权限标识。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 具备该权限时为 true。
    /// </returns>
    private async Task<bool> TryDemandAsync(string permCode)
    {
        if (_rbac.TryDemand(permCode, out var deny))
            return true;
        await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
        return false;
    }

    /// <summary>
    /// 解析父菜单 Id。
    /// </summary>
    /// <param name="value">
    /// 录入文本。
    /// </param>
    /// <returns>
    /// 父菜单 Id。空白时为 1。
    /// </returns>
    private static long ParseParentId(string value)
    {
        var text = (value ?? string.Empty).Trim();
        if (text.Length == 0)
            return 1;
        if (long.TryParse(text, out var parentId) && parentId >= 1)
            return parentId;
        throw new InvalidOperationException("ui.text.parentid.invalid");
    }

    /// <summary>
    /// 解析 1/0 标志。
    /// </summary>
    /// <param name="value">
    /// 录入值。
    /// </param>
    /// <param name="label">
    /// 字段名。
    /// </param>
    /// <returns>
    /// 1 或 0。
    /// </returns>
    /// <remarks>
    /// 允许 1/0、是/否、允许/拒绝、true/false。
    /// </remarks>
    private static int ParseFlag(string value, string label)
    {
        var text = (value ?? string.Empty).Trim();
        if (text is "1" or "是" or "允许" || text.Equals("true", StringComparison.OrdinalIgnoreCase) || text.Equals("y", StringComparison.OrdinalIgnoreCase))
            return 1;
        if (text is "0" or "否" or "拒绝" || text.Equals("false", StringComparison.OrdinalIgnoreCase) || text.Equals("n", StringComparison.OrdinalIgnoreCase))
            return 0;
        throw new InvalidOperationException(label + "ui.text.onlyorcanbeentered.message");
    }

    /// <summary>
    /// 按关键字过滤用户。
    /// </summary>
    private void ApplyUserFilter()
    {
        var keyword = TaktKeyword.Canonical(UserKeyword);
        if (!string.Equals(UserKeyword, keyword, StringComparison.Ordinal))
            UserKeyword = keyword;
        Users.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? _usersAll
            : _usersAll.Where(x =>
                Contains(x.UserCode, keyword)
                || Contains(x.UserName, keyword)
                || Contains(x.NickName, keyword)
                || Contains(x.Email, keyword)
                || Contains(x.UserType, keyword)
                || Contains(x.UserTypeName, keyword)
                || Contains(x.Avatar, keyword)));
    }

    /// <summary>
    /// 按关键字过滤角色。
    /// </summary>
    private void ApplyRoleFilter()
    {
        var keyword = TaktKeyword.Canonical(RoleKeyword);
        if (!string.Equals(RoleKeyword, keyword, StringComparison.Ordinal))
            RoleKeyword = keyword;
        Roles.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? _rolesAll
            : _rolesAll.Where(x =>
                Contains(x.RoleCode, keyword)
                || Contains(x.RoleName, keyword)));
    }

    /// <summary>
    /// 按关键字过滤权限信息。
    /// </summary>
    private void ApplyCatalogFilter()
    {
        var keyword = TaktKeyword.Canonical(CatalogKeyword);
        if (!string.Equals(CatalogKeyword, keyword, StringComparison.Ordinal))
            CatalogKeyword = keyword;
        if (TaktStringHelper.IsNullOrWhiteSpace(keyword))
        {
            Catalog.SetItems(_catalogMenus);
            return;
        }

        var matched = _catalogMenus.Where(x =>
            Contains(x.MenuCode, keyword)
            || Contains(x.MenuName, keyword)
            || Contains(x.DisplayName, keyword)
            || Contains(x.MenuType, keyword)
            || Contains(x.MenuTypeName, keyword)
            || Contains(x.Permission, keyword)
            || Contains(x.ParentId.ToString(), keyword)).ToList();
        var byId = new Dictionary<long, TaktSerialTxtMenuDto>();
        foreach (var item in _catalogMenus)
        {
            if (item.Id > 0 && !byId.ContainsKey(item.Id))
                byId[item.Id] = item;
        }

        var keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in matched)
        {
            var current = item;
            while (current is not null)
            {
                var code = current.MenuCode?.Trim() ?? string.Empty;
                if (code.Length == 0 || !keep.Add(code))
                    break;
                if (current.ParentId == 1)
                    break;
                current = byId.TryGetValue(current.ParentId, out var found) ? found : null;
            }
        }

        Catalog.SetItems(_catalogMenus.Where(x => keep.Contains(x.MenuCode?.Trim() ?? string.Empty)));
    }

    /// <summary>
    /// 按关键字过滤角色用户。
    /// </summary>
    private void ApplyUserRoleFilter()
    {
        var keyword = TaktKeyword.Canonical(UserRoleKeyword);
        if (!string.Equals(UserRoleKeyword, keyword, StringComparison.Ordinal))
            UserRoleKeyword = keyword;
        UserRoles.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? _userRolesAll
            : _userRolesAll.Where(x =>
                Contains(x.UserCode, keyword)
                || Contains(x.RoleCode, keyword)
                || Contains(x.RoleName, keyword)));
    }

    /// <summary>
    /// 按角色与权限编码过滤角色菜单。
    /// </summary>
    private void ApplyGrantFilter()
    {
        var role = TaktKeyword.Canonical(GrantRoleCode);
        if (!string.Equals(GrantRoleCode, role, StringComparison.Ordinal))
            GrantRoleCode = role;
        var code = TaktKeyword.Canonical(GrantMenuCode);
        if (!string.Equals(GrantMenuCode, code, StringComparison.Ordinal))
            GrantMenuCode = code;
        Grants.SetItems(_grantsAll.Where(x =>
            (role.Length == 0 || Contains(x.RoleCode, role) || Contains(x.RoleName, role))
            && (code.Length == 0 || Contains(x.MenuCode, code))));
    }

    /// <summary>
    /// 忽略大小写包含。
    /// </summary>
    /// <param name="value">
    /// 原值。
    /// </param>
    /// <param name="keyword">
    /// 关键字。
    /// </param>
    /// <returns>
    /// 包含时为 true。
    /// </returns>
    private static bool Contains(string? value, string keyword)
        => TaktKeyword.Contains(value, keyword);

    /// <summary>
    /// 新增用户并弹出录入窗。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCreateUser))]
    private async Task NewUserAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionUserCreate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.addnewuser.message",
            [
                new TaktDialogField("ui.text.usercode.label", string.Empty, false, true),
                new TaktDialogField("ui.text.username.label", string.Empty, false, true),
                new TaktDialogField("ui.text.nickname.label", string.Empty, false, true),
                new TaktDialogField("ui.text.email.label", string.Empty, false, true),
                new TaktDialogField("ui.text.usertype.label", TaktUserRoles.EndUserName, false, true, TaktUserRoles.UserTypeNames),
                new TaktDialogField("ui.text.avatar.label", string.Empty, isAvatar: true),
                new TaktDialogField("ui.text.enabled.label", "1", false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.sequencenumber.label", "0", pattern: TaktSortOrder.Pattern),
                new TaktDialogField("ui.text.builtin.label", "0", true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.extfield.label", string.Empty),
                new TaktDialogField("ui.text.remark.label", string.Empty)
            ]);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { userName = values[0], displayName = values[1], userType = values[4], avatar = values[5], isEnabled = values[6] };
        try
        {
            _users.CreateSerialTxtUserAsync(new TaktSerialTxtUserCreateDto { UserCode = values[0], UserName = values[1], NickName = values[2], Email = values[3], UserType = values[4], Avatar = values[5], IsEnabled = ParseFlag(values[6], "ui.text.enabled.label"), SortOrder = TaktSortOrder.Parse(values[7]), ExtField = values[9], Remark = values[10] }).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.newusershavebeenadded.message" + values[0].Trim();
            WritePermLog("NewUser", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("NewUser", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtoadduser.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑当前选中用户。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEditUser))]
    private async Task EditSelectedUserAsync()
    {
        if (!CanEditUser() || SelectedUser is null)
        {
            StatusText = "ui.text.pleaseselecttheusertoeditfirst.message";
            return;
        }

        await EditUserAsync(SelectedUser);
    }

    /// <summary>
    /// 删除当前选中用户。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDeleteUser))]
    private async Task DeleteSelectedUserAsync()
    {
        var rows = TaktSelectedRows.OfType<TaktSerialTxtUserDto>(SelectedUsers);
        if (rows.Count == 0 && SelectedUser is not null)
            rows.Add(SelectedUser);
        if (!CanDeleteUser() || rows.Count == 0)
        {
            StatusText = "ui.text.pleaseselecttheusertodeletefirst.message";
            return;
        }

        await DeleteUsersAsync(rows);
    }

    /// <summary>
    /// 导入用户 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImportUser))]
    private async Task ImportUsersAsync()
        => await ImportTableAsync("ui.text.user2.label", ["ui.text.usercode.label", "ui.text.username.label", "ui.text.nickname.label", "ui.text.email.label", "ui.text.usertype.label", "ui.text.avatar.label", "ui.text.enabled.label"], ImportUserRows);

    /// <summary>
    /// 导出用户 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportUser))]
    private async Task ExportUsersAsync()
        => await ExportTableAsync(
            "ui.text.user2.label",
            ["ui.text.usercode.label", "ui.text.username.label", "ui.text.nickname.label", "ui.text.email.label", "ui.text.usertype.label", "ui.text.avatar.label", "ui.text.enabled.label"],
            Users.AllItems.Select(x => (IReadOnlyList<string>)[x.UserCode, x.UserName, x.NickName, x.Email, x.UserTypeName, x.Avatar, x.IsEnabled.ToString()]).ToList(),
            Users.PageItems.Select(x => (IReadOnlyList<string>)[x.UserCode, x.UserName, x.NickName, x.Email, x.UserTypeName, x.Avatar, x.IsEnabled.ToString()]).ToList());

    /// <summary>
    /// 新增角色并弹出录入窗。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCreateRole))]
    private async Task NewRoleAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionRoleCreate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.addnewrole.message",
            [
                new TaktDialogField("ui.text.rolecode.label", string.Empty, false, true),
                new TaktDialogField("ui.text.charactername.label", string.Empty, false, true),
                new TaktDialogField("ui.text.enabled.label", "1", false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.sequencenumber.label", "0", pattern: TaktSortOrder.Pattern),
                new TaktDialogField("ui.text.builtin.label", "0", true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.extfield.label", string.Empty),
                new TaktDialogField("ui.text.remark.label", string.Empty)
            ]);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { roleCode = values[0], roleName = values[1], isEnabled = values[2] };
        try
        {
            _roles.CreateSerialTxtRoleAsync(new TaktSerialTxtRoleCreateDto { RoleCode = values[0], RoleName = values[1], IsEnabled = ParseFlag(values[2], "ui.text.enabled.label"), SortOrder = TaktSortOrder.Parse(values[3]), ExtField = values[5], Remark = values[6] }).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.newroleshavebeenadded.message" + values[0].Trim();
            WritePermLog("NewRole", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("NewRole", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtoaddcharacter.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑当前选中角色。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEditRole))]
    private async Task EditSelectedRoleAsync()
    {
        if (!CanEditRole() || SelectedRole is null)
        {
            StatusText = "ui.text.pleaseselecttheroleyouwanttoeditfirst.message";
            return;
        }

        await EditRoleAsync(SelectedRole);
    }

    /// <summary>
    /// 删除当前选中角色。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDeleteRole))]
    private async Task DeleteSelectedRoleAsync()
    {
        var rows = TaktSelectedRows.OfType<TaktSerialTxtRoleDto>(SelectedRoles);
        if (rows.Count == 0 && SelectedRole is not null)
            rows.Add(SelectedRole);
        if (!CanDeleteRole() || rows.Count == 0)
        {
            StatusText = "ui.text.pleaseselecttheroleyouwanttodeletefirst.message";
            return;
        }

        await DeleteRolesAsync(rows);
    }

    /// <summary>
    /// 导入角色 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImportRole))]
    private async Task ImportRolesAsync()
        => await ImportTableAsync("ui.text.role.label", ["ui.text.rolecode.label", "ui.text.charactername.label", "ui.text.enabled.label"], ImportRoleRows);

    /// <summary>
    /// 导出角色 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportRole))]
    private async Task ExportRolesAsync()
        => await ExportTableAsync(
            "ui.text.role.label",
            ["ui.text.rolecode.label", "ui.text.charactername.label", "ui.text.enabled.label"],
            Roles.AllItems.Select(x => (IReadOnlyList<string>)[x.RoleCode, x.RoleName, x.IsEnabled.ToString()]).ToList(),
            Roles.PageItems.Select(x => (IReadOnlyList<string>)[x.RoleCode, x.RoleName, x.IsEnabled.ToString()]).ToList());

    /// <summary>
    /// 新增权限并弹出录入窗。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCreateMenu))]
    private async Task NewCatalogAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionMenuCreate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.addnewperms.message",
            [
                new TaktDialogField("ui.text.menucode.label", string.Empty, false, true),
                new TaktDialogField("ui.text.menuname.label", string.Empty, false, true),
                new TaktDialogField("ui.text.menutype.label", TaktMenuTypes.MenuName, false, true, TaktMenuTypes.Names),
                new TaktDialogField("ui.text.permissionencoding.label", string.Empty, false, true),
                new TaktDialogField("ui.text.parentid.label", "1"),
                new TaktDialogField("ui.text.enabled.label", "1", false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.i18nkey.label", string.Empty),
                new TaktDialogField("ui.text.menuicon.label", string.Empty),
                new TaktDialogField("ui.text.routepath.label", string.Empty),
                new TaktDialogField("ui.text.sequencenumber.label", "0", pattern: TaktSortOrder.Pattern),
                new TaktDialogField("ui.text.menulevel.label", string.Empty, true),
                new TaktDialogField("ui.text.menupath.label", string.Empty, true),
                new TaktDialogField("ui.text.isleaf.label", "0", true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.isvisible.label", "1", false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.builtin.label", "0", true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.extfield.label", string.Empty),
                new TaktDialogField("ui.text.remark.label", string.Empty)
            ]);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { menuCode = values[0], menuName = values[1], menuType = values[2], permission = values[3], parentId = values[4], isEnabled = values[5] };
        try
        {
            _perm.CreateSerialTxtMenuAsync(new TaktSerialTxtMenuCreateDto { MenuCode = values[0], MenuName = values[1], MenuType = values[2], Permission = values[3], ParentId = ParseParentId(values[4]), IsEnabled = ParseFlag(values[5], "ui.text.enabled.label"), I18nKey = values[6], Icon = values[7], RoutePath = values[8], SortOrder = TaktSortOrder.Parse(values[9]), IsVisible = ParseFlag(values[13], "ui.text.isvisible.label"), ExtField = values[15], Remark = values[16] }).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.permshavebeenadded.message" + values[0].Trim();
            WritePermLog("NewCatalog", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("NewCatalog", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtoaddpermission.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑当前选中权限。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEditCatalog))]
    private async Task EditSelectedCatalogAsync()
    {
        if (!CanEditCatalog() || SelectedCatalog is null)
        {
            StatusText = "ui.text.pleaseselectthepermsyouwanttoeditfirst.message";
            return;
        }

        await EditCatalogAsync(SelectedCatalog);
    }

    /// <summary>
    /// 删除当前选中权限。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDeleteCatalog))]
    private async Task DeleteSelectedCatalogAsync()
    {
        var rows = TaktSelectedRows.OfType<TaktSerialTxtMenuDto>(SelectedCatalogs);
        if (rows.Count == 0 && SelectedCatalog is not null)
            rows.Add(SelectedCatalog);
        if (!CanDeleteCatalog() || rows.Count == 0)
        {
            StatusText = "ui.text.pleaseselectthepermsyouwanttodeletefirst.message";
            return;
        }

        await DeleteCatalogsAsync(rows);
    }

    /// <summary>
    /// 导入权限 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImportMenu))]
    private async Task ImportCatalogAsync()
        => await ImportTableAsync("ui.text.permission.title", ["ui.text.menucode.label", "ui.text.menuname.label", "ui.text.menutype.label", "ui.text.permissionencoding.label", "ui.text.parentid.label", "ui.text.enabled.label"], ImportCatalogRows);

    /// <summary>
    /// 导出权限 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportMenu))]
    private async Task ExportCatalogAsync()
        => await ExportTableAsync(
            "ui.text.permission.title",
            ["ui.text.menucode.label", "ui.text.menuname.label", "ui.text.menutype.label", "ui.text.permissionencoding.label", "ui.text.parentid.label", "ui.text.enabled.label"],
            Catalog.AllItems.Select(x => (IReadOnlyList<string>)[x.MenuCode, x.MenuName, x.MenuTypeName, x.Permission, x.ParentId.ToString(), x.IsEnabled.ToString()]).ToList(),
            Catalog.PageItems.Select(x => (IReadOnlyList<string>)[x.MenuCode, x.MenuName, x.MenuTypeName, x.Permission, x.ParentId.ToString(), x.IsEnabled.ToString()]).ToList());

    /// <summary>
    /// 新增角色用户：先穿梭未分配用户，再穿梭分配角色。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCreateUserRole))]
    private async Task NewUserRoleAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionUserRoleCreate))
            return;

        var assigned = _userRolesAll
            .Select(x => x.UserCode.Trim())
            .Where(x => x.Length > 0)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var unassigned = _usersAll
            .Where(x => x.IsEnabled != 0 && !assigned.Contains(x.UserCode.Trim()))
            .Select(x => new TaktTransferItem(x.UserCode, x.UserName + " (" + x.UserCode + ")"))
            .ToList();
        if (unassigned.Count == 0)
        {
            await _dialogs.ShowErrorAsync("ui.text.addnewuserrole.message", "ui.text.nounassignedusers.empty");
            return;
        }

        var userNames = await _dialogs.PromptTransferAsync(
            "ui.text.addnewuserrole.message",
            "ui.text.unassignedusers.message",
            unassigned,
            [],
            true,
            requireSelectionMessage: "ui.text.selectatleastoneuser.message");
        if (userNames is null)
            return;

        var roleItems = _rolesAll
            .Where(x => x.IsEnabled != 0)
            .Select(x => new TaktTransferItem(x.RoleCode, TaktLocalizer.T(x.RoleName) + " (" + x.RoleCode + ")"))
            .ToList();
        var roleCodes = await _dialogs.PromptTransferAsync(
            "ui.text.assignroles.message",
            string.Join(", ", userNames),
            roleItems,
            [],
            true);
        if (roleCodes is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { userNames, roleCodes };
        try
        {
            foreach (var userName in userNames)
                _userRoles.ReplaceSerialTxtUserRoleByUserAsync(userName, roleCodes).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.assignedroles.message" + string.Join(", ", userNames) + " / " + string.Join(", ", roleCodes);
            WritePermLog("NewUserRole", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("NewUserRole", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtoadduserrole.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑角色用户：穿梭框修改当前用户的角色。
    /// </summary>
    /// <param name="row">
    /// 角色用户行。
    /// </param>
    public async Task EditUserRoleAsync(TaktSerialTxtUserRoleDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionUserRoleUpdate))
            return;

        var selected = _userRolesAll
            .Where(x => string.Equals(x.UserCode, row.UserCode, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.RoleCode.Trim())
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var items = _rolesAll
            .Where(x => x.IsEnabled != 0 || selected.Contains(x.RoleCode, StringComparer.OrdinalIgnoreCase))
            .Select(x => new TaktTransferItem(x.RoleCode, TaktLocalizer.T(x.RoleName) + " (" + x.RoleCode + ")"))
            .ToList();
        var values = await _dialogs.PromptTransferAsync("ui.text.edituserrole.message", row.UserCode, items, selected, true);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { userName = row.UserCode, roleCodes = values };
        try
        {
            _userRoles.ReplaceSerialTxtUserRoleByUserAsync(row.UserCode, values).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.assignedroles.message" + row.UserCode + " / " + string.Join(", ", values);
            WritePermLog("EditUserRole", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("EditUserRole", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtosaveuserrole.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑当前选中角色用户。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEditUserRole))]
    private async Task EditSelectedUserRoleAsync()
    {
        if (!CanEditUserRole() || SelectedUserRole is null)
        {
            StatusText = "ui.text.pleaseselecttheuserroleyouwanttoeditfirst.message";
            return;
        }

        await EditUserRoleAsync(SelectedUserRole);
    }

    /// <summary>
    /// 删除角色用户并弹出确认窗。
    /// </summary>
    /// <param name="row">
    /// 角色用户行。
    /// </param>
    public async Task DeleteUserRoleAsync(TaktSerialTxtUserRoleDto row)
        => await DeleteUserRolesAsync([row]);

    /// <summary>
    /// 删除已选角色用户并弹出确认窗。
    /// </summary>
    /// <param name="rows">
    /// 已选角色用户。
    /// </param>
    public async Task DeleteUserRolesAsync(IReadOnlyList<TaktSerialTxtUserRoleDto> rows)
    {
        if (rows.Count == 0)
            return;
        if (!await TryDemandAsync(TaktPermCodes.ActionUserRoleDelete))
            return;

        var confirm = rows.Count == 1
            ? "ui.text.confirmdeletionofuserrole.confirm" + rows[0].UserCode + " / " + rows[0].RoleCode + " ？"
            : "ui.text.confirmdeleteselected.confirm" + rows.Count + "ui.text.userrolerecordsirreversible.fragment";
        if (!await _dialogs.ConfirmAsync("ui.text.deleteuserrole.message", confirm))
            return;

        var sw = Stopwatch.StartNew();
        var request = new { ids = rows.Select(x => x.Id).ToArray() };
        try
        {
            foreach (var row in rows)
                _userRoles.DeleteSerialTxtUserRoleAsync(row.Id).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = rows.Count == 1
                ? "ui.text.userroledeleted.message" + rows[0].UserCode + " / " + rows[0].RoleCode
                : "ui.text.deletedrecords.message" + rows.Count + "ui.text.userrolerecords.fragment";
            WritePermLog("DeleteUserRole", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("DeleteUserRole", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtodeleteuserrole.error", ex.Message);
        }
    }

    /// <summary>
    /// 删除当前选中角色用户。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDeleteUserRole))]
    private async Task DeleteSelectedUserRoleAsync()
    {
        var rows = TaktSelectedRows.OfType<TaktSerialTxtUserRoleDto>(SelectedUserRoles);
        if (rows.Count == 0 && SelectedUserRole is not null)
            rows.Add(SelectedUserRole);
        if (!CanDeleteUserRole() || rows.Count == 0)
        {
            StatusText = "ui.text.pleaseselecttheuserroletodeletefirst.message";
            return;
        }

        await DeleteUserRolesAsync(rows);
    }

    /// <summary>
    /// 导入角色用户 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImportUserRole))]
    private async Task ImportUserRolesAsync()
        => await ImportTableAsync("ui.text.userrole.title", ["ui.text.usercode.label", "ui.text.rolecode.label", "ui.text.charactername.label"], ImportUserRoleRows);

    /// <summary>
    /// 导出角色用户 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportUserRole))]
    private async Task ExportUserRolesAsync()
        => await ExportTableAsync(
            "ui.text.userrole.title",
            ["ui.text.usercode.label", "ui.text.rolecode.label", "ui.text.charactername.label"],
            UserRoles.AllItems.Select(x => (IReadOnlyList<string>)[x.UserCode, x.RoleCode, x.RoleName]).ToList(),
            UserRoles.PageItems.Select(x => (IReadOnlyList<string>)[x.UserCode, x.RoleCode, x.RoleName]).ToList());

    /// <summary>
    /// 新增角色菜单并弹出录入窗。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCreateRoleMenu))]
    private async Task NewGrantAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionRoleMenuCreate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.addroleperms.message",
            [
                new TaktDialogField("ui.text.rolecode.label", GrantRoleCode, false, true),
                new TaktDialogField("ui.text.menucode.label", GrantMenuCode, false, true),
                new TaktDialogField("ui.text.allow.label", GrantAllowed ? "1" : "0", false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.extfield.label", string.Empty),
                new TaktDialogField("ui.text.remark.label", string.Empty)
            ]);
        if (values is null)
            return;

        var sw = Stopwatch.StartNew();
        var request = new { roleCode = values[0], permCode = values[1], allowed = values[2] };
        try
        {
            _grants.CreateSerialTxtRoleMenuAsync(new TaktSerialTxtRoleMenuCreateDto { RoleCode = values[0], MenuCode = values[1], IsGranted = ParseFlag(values[2], "允许"), ExtField = values[3], Remark = values[4] }).GetAwaiter().GetResult();
            _ = ReloadCoreAsync();
            StatusText = "ui.text.newrolepermshavebeenadded.message" + values[0].Trim() + " / " + values[1].Trim();
            WritePermLog("NewGrant", request, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WritePermLog("NewGrant", request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.failedtoaddroleperms.error", ex.Message);
        }
    }

    /// <summary>
    /// 编辑当前选中角色菜单。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEditGrant))]
    private async Task EditSelectedGrantAsync()
    {
        if (!CanEditGrant() || SelectedGrant is null)
        {
            StatusText = "ui.text.pleaseselecttherolepermsyouwanttoeditfirst.message";
            return;
        }

        await EditGrantAsync(SelectedGrant);
    }

    /// <summary>
    /// 删除当前选中角色菜单。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDeleteGrant))]
    private async Task DeleteSelectedGrantAsync()
    {
        var rows = TaktSelectedRows.OfType<TaktSerialTxtRoleMenuDto>(SelectedGrants);
        if (rows.Count == 0 && SelectedGrant is not null)
            rows.Add(SelectedGrant);
        if (!CanDeleteGrant() || rows.Count == 0)
        {
            StatusText = "ui.text.pleaseselecttherolemenusyouwanttodeletef.message";
            return;
        }

        await DeleteGrantsAsync(rows);
    }

    /// <summary>
    /// 导入角色菜单 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImportRoleMenu))]
    private async Task ImportGrantsAsync()
        => await ImportTableAsync("ui.text.roleperms.title", ["ui.text.role.label", "ui.text.menucode.label", "允许"], ImportGrantRows);

    /// <summary>
    /// 导出角色菜单 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportRoleMenu))]
    private async Task ExportGrantsAsync()
        => await ExportTableAsync(
            "ui.text.roleperms.title",
            ["ui.text.role.label", "ui.text.menucode.label", "允许"],
            Grants.AllItems.Select(x => (IReadOnlyList<string>)[x.RoleCode, x.MenuCode, x.IsGranted.ToString()]).ToList(),
            Grants.PageItems.Select(x => (IReadOnlyList<string>)[x.RoleCode, x.MenuCode, x.IsGranted.ToString()]).ToList());

    /// <summary>
    /// 弹出导入窗后选择 Excel 并导入当前表。
    /// </summary>
    /// <param name="label">
    /// 表名。
    /// </param>
    /// <param name="headers">
    /// 导入模板表头。
    /// </param>
    /// <param name="import">
    /// 导入处理。
    /// </param>
    /// <remarks>
    /// 导入窗提供模板下载和上传。模板只含表头。
    /// </remarks>
    private async Task ImportTableAsync(string label, IReadOnlyList<string> headers, Func<IReadOnlyList<string[]>, TaktImportSummary> import)
    {
        var permCode = label switch
        {
            "ui.text.user2.label" => TaktPermCodes.ActionUserImport,
            "ui.text.role.label" => TaktPermCodes.ActionRoleImport,
            "ui.text.permission.title" => TaktPermCodes.ActionMenuImport,
            "ui.text.userrole.title" => TaktPermCodes.ActionUserRoleImport,
            _ => TaktPermCodes.ActionRoleMenuImport
        };
        if (!_rbac.TryDemand(permCode, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        while (true)
        {
            var choice = await _dialogs.ShowImportAsync(
                "ui.text.import.label" + label,
                "ui.text.msgimportstepdownload.message\nui.text.msgimportstepfill.message");
            if (choice == TaktImportDialogChoice.DownloadTemplate)
            {
                await DownloadImportTemplateAsync(label, headers);
                continue;
            }

            if (choice != TaktImportDialogChoice.Upload)
            {
                StatusText = "ui.text.importcanceled.message" + label + "。";
                return;
            }

            break;
        }

        var picker = new FileOpenPicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            ViewMode = PickerViewMode.List
        };
        picker.FileTypeFilter.Add(".xlsx");
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSingleFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = "ui.text.importcanceled.message" + label + "。";
            return;
        }

        var sw = Stopwatch.StartNew();
        var request = new { label, path = file.Path };
        try
        {
            var rows = TaktPermTableFile.ReadXlsx(file.Path);
            var summary = import(rows);
            _ = ReloadCoreAsync();
            StatusText = summary.Format();
            WritePermLog("Import" + label, request, StatusText, summary.Errors == 0, (int)sw.ElapsedMilliseconds);
            await summary.ShowAsync(_dialogs);
        }
        catch (Exception ex)
        {
            WritePermLog("Import" + label, request, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.import.label" + label + "ui.text.failed.error", ex.Message);
        }
    }

    /// <summary>
    /// 下载当前表的 Excel 导入模板。
    /// </summary>
    /// <param name="label">
    /// 表名。
    /// </param>
    /// <param name="headers">
    /// 模板表头。
    /// </param>
    /// <remarks>
    /// 模板只含表头，不含数据行。空表也可下载。
    /// </remarks>
    private async Task DownloadImportTemplateAsync(string label, IReadOnlyList<string> headers)
    {
        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = TaktDownloadName.Template(label),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = "ui.text.templatedownloadcanceled.message";
            return;
        }

        try
        {
            TaktPermTableFile.WriteXlsx(file.Path, headers, []);
            StatusText = "ui.text.templatedownloadsuccessful.success" + file.Path;
            await _dialogs.ShowInfoAsync("ui.text.templatedownload.message", StatusText);
        }
        catch (Exception ex)
        {
            StatusText = "ui.text.templatedownloadfailed2.error" + ex.Message;
            await _dialogs.ShowErrorAsync("ui.text.templatedownloadfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 弹出导出范围窗后选择路径并导出当前表 Excel。
    /// </summary>
    /// <param name="label">
    /// 表名。
    /// </param>
    /// <param name="headers">
    /// 表头。
    /// </param>
    /// <param name="allRows">
    /// 当前查询的全部数据行。
    /// </param>
    /// <param name="currentRows">
    /// 当前页数据行。
    /// </param>
    /// <remarks>
    /// 全部写出 allRows，当前写出 currentRows。建议文件名为表名_yyyyMMddHHmmss。
    /// </remarks>
    private async Task ExportTableAsync(
        string label,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> allRows,
        IReadOnlyList<IReadOnlyList<string>> currentRows)
    {
        var permCode = label switch
        {
            "ui.text.user2.label" => TaktPermCodes.ActionUserExport,
            "ui.text.role.label" => TaktPermCodes.ActionRoleExport,
            "ui.text.permission.title" => TaktPermCodes.ActionMenuExport,
            "ui.text.userrole.title" => TaktPermCodes.ActionUserRoleExport,
            _ => TaktPermCodes.ActionRoleMenuExport
        };
        if (!_rbac.TryDemand(permCode, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        if (allRows.Count == 0)
        {
            StatusText = "ui.text.pleasequerythedatafirstandthenexportit.message";
            await _dialogs.ShowInfoAsync("ui.text.export.label", StatusText);
            return;
        }

        var choice = await _dialogs.ShowExportAsync(
            "ui.text.export.label",
            "ui.text.pleaseselecttheexportscope.required",
            allRows.Count,
            currentRows.Count);
        if (choice == TaktExportDialogChoice.Cancel)
        {
            StatusText = "ui.text.exportcanceled.message" + label + "。";
            return;
        }

        var rows = choice == TaktExportDialogChoice.Current ? currentRows : allRows;
        if (rows.Count == 0)
        {
            StatusText = "ui.text.therearenoexportablerecordsforthecurrentpage.message";
            await _dialogs.ShowInfoAsync("ui.text.export.label", StatusText);
            return;
        }

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = TaktDownloadName.Stamp(label),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = "ui.text.exportcanceled.message" + label + "。";
            return;
        }

        try
        {
            TaktPermTableFile.WriteXlsx(file.Path, headers, rows);
            StatusText = "ui.text.exportsuccessful.success" + rows.Count + "ui.text.records.fragment" + file.Path;
            await _dialogs.ShowInfoAsync("ui.text.exportresults.message", StatusText);
        }
        catch (Exception ex)
        {
            StatusText = "ui.text.export.label" + label + "ui.text.failure.error" + ex.Message;
            await _dialogs.ShowErrorAsync("ui.text.exportfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 导入用户行：已存在则更新，不存在则新增。
    /// </summary>
    /// <param name="rows">
    /// 含表头的 Excel 行。
    /// </param>
    /// <returns>
    /// 导入汇总。
    /// </returns>
    /// <remarks>
    /// 用户编码已存在则更新，否则新增。单行失败计入错误并继续。
    /// </remarks>
    private TaktImportSummary ImportUserRows(IReadOnlyList<string[]> rows)
    {
        RequireHeader(rows[0], "ui.text.usercode.label", "ui.text.username.label", "ui.text.nickname.label", "ui.text.email.label", "ui.text.usertype.label", "ui.text.avatar.label", "ui.text.enabled.label");
        var summary = new TaktImportSummary();
        for (var i = 1; i < rows.Count; i++)
        {
            try
            {
                var row = RequireColumns(rows[i], 7, i + 1);
                var existing = _usersAll.FirstOrDefault(x => string.Equals(x.UserCode, row[0].Trim(), StringComparison.OrdinalIgnoreCase));
                if (existing is null)
                {
                    _users.CreateSerialTxtUserAsync(new TaktSerialTxtUserCreateDto { UserCode = row[0], UserName = row[1], NickName = row[2], Email = row[3], UserType = row[4], Avatar = row[5], IsEnabled = ParseFlag(row[6], "ui.text.enabled.label") }).GetAwaiter().GetResult();
                    summary.AddInserted();
                }
                else
                {
                    _users.UpdateSerialTxtUserAsync(new TaktSerialTxtUserUpdateDto { Id = existing.Id, UserCode = existing.UserCode, UserName = row[1], NickName = row[2], Email = row[3], UserType = row[4], Avatar = row[5], IsEnabled = ParseFlag(row[6], "ui.text.enabled.label") }).GetAwaiter().GetResult();
                    summary.AddUpdated();
                }
            }
            catch (Exception ex)
            {
                summary.AddError(i + 1, ex.Message);
            }
        }

        return summary;
    }

    /// <summary>
    /// 导入角色行：已存在则更新，不存在则新增。
    /// </summary>
    /// <param name="rows">
    /// 含表头的 Excel 行。
    /// </param>
    /// <returns>
    /// 导入汇总。
    /// </returns>
    /// <remarks>
    /// 角色编码已存在则更新，否则新增。单行失败计入错误并继续。
    /// </remarks>
    private TaktImportSummary ImportRoleRows(IReadOnlyList<string[]> rows)
    {
        RequireHeader(rows[0], "ui.text.rolecode.label", "ui.text.charactername.label", "ui.text.enabled.label");
        var summary = new TaktImportSummary();
        for (var i = 1; i < rows.Count; i++)
        {
            try
            {
                var row = RequireColumns(rows[i], 3, i + 1);
                var existing = _rolesAll.FirstOrDefault(x => string.Equals(x.RoleCode, row[0].Trim(), StringComparison.OrdinalIgnoreCase));
                if (existing is null)
                {
                    _roles.CreateSerialTxtRoleAsync(new TaktSerialTxtRoleCreateDto { RoleCode = row[0], RoleName = row[1], IsEnabled = ParseFlag(row[2], "ui.text.enabled.label") }).GetAwaiter().GetResult();
                    summary.AddInserted();
                }
                else
                {
                    _roles.UpdateSerialTxtRoleAsync(new TaktSerialTxtRoleUpdateDto { Id = existing.Id, RoleCode = existing.RoleCode, RoleName = row[1], IsEnabled = ParseFlag(row[2], "ui.text.enabled.label") }).GetAwaiter().GetResult();
                    summary.AddUpdated();
                }
            }
            catch (Exception ex)
            {
                summary.AddError(i + 1, ex.Message);
            }
        }

        return summary;
    }

    /// <summary>
    /// 导入权限行：已存在则更新，不存在则新增。
    /// </summary>
    /// <param name="rows">
    /// 含表头的 Excel 行。
    /// </param>
    /// <returns>
    /// 导入汇总。
    /// </returns>
    /// <remarks>
    /// 权限编码已存在则更新，否则新增。单行失败计入错误并继续。
    /// </remarks>
    private TaktImportSummary ImportCatalogRows(IReadOnlyList<string[]> rows)
    {
        RequireHeader(rows[0], "ui.text.menucode.label", "ui.text.menuname.label", "ui.text.menutype.label", "ui.text.permissionencoding.label", "ui.text.parentid.label", "ui.text.enabled.label");
        var summary = new TaktImportSummary();
        for (var i = 1; i < rows.Count; i++)
        {
            try
            {
                var row = RequireColumns(rows[i], 6, i + 1);
                var existing = _catalogAll.FirstOrDefault(x => string.Equals(x.MenuCode, row[0].Trim(), StringComparison.OrdinalIgnoreCase));
                if (existing is null)
                {
                    _perm.CreateSerialTxtMenuAsync(new TaktSerialTxtMenuCreateDto { MenuCode = row[0], MenuName = row[1], MenuType = row[2], Permission = row[3], ParentId = ParseParentId(row[4]), IsEnabled = ParseFlag(row[5], "ui.text.enabled.label") }).GetAwaiter().GetResult();
                    summary.AddInserted();
                }
                else
                {
                    _perm.UpdateSerialTxtMenuAsync(new TaktSerialTxtMenuUpdateDto { Id = existing.Id, MenuCode = existing.MenuCode, MenuName = row[1], MenuType = row[2], Permission = row[3], ParentId = ParseParentId(row[4]), IsEnabled = ParseFlag(row[5], "ui.text.enabled.label") }).GetAwaiter().GetResult();
                    summary.AddUpdated();
                }
            }
            catch (Exception ex)
            {
                summary.AddError(i + 1, ex.Message);
            }
        }

        return summary;
    }

    /// <summary>
    /// 导入角色用户行。
    /// </summary>
    /// <param name="rows">
    /// 含表头的 Excel 行。
    /// </param>
    /// <returns>
    /// 导入汇总。
    /// </returns>
    /// <remarks>
    /// 用户编码加角色编码已存在则更新，否则新增。单行失败计入错误并继续。
    /// </remarks>
    private TaktImportSummary ImportUserRoleRows(IReadOnlyList<string[]> rows)
    {
        RequireHeader(rows[0], "ui.text.usercode.label", "ui.text.rolecode.label");
        var summary = new TaktImportSummary();
        for (var i = 1; i < rows.Count; i++)
        {
            try
            {
                var row = RequireColumns(rows[i], 2, i + 1);
                var existing = _userRolesAll.FirstOrDefault(x =>
                    string.Equals(x.UserCode, row[0].Trim(), StringComparison.OrdinalIgnoreCase)
                    && string.Equals(x.RoleCode, row[1].Trim(), StringComparison.OrdinalIgnoreCase));
                _userRoles.CreateSerialTxtUserRoleAsync(new TaktSerialTxtUserRoleCreateDto { UserCode = row[0], RoleCode = row[1] }).GetAwaiter().GetResult();
                if (existing is null)
                    summary.AddInserted();
                else
                    summary.AddUpdated();
            }
            catch (Exception ex)
            {
                summary.AddError(i + 1, ex.Message);
            }
        }

        return summary;
    }

    /// <summary>
    /// 导入角色菜单行。
    /// </summary>
    /// <param name="rows">
    /// 含表头的 Excel 行。
    /// </param>
    /// <returns>
    /// 导入汇总。
    /// </returns>
    /// <remarks>
    /// 角色编码加权限编码已存在则更新，否则新增。单行失败计入错误并继续。
    /// </remarks>
    private TaktImportSummary ImportGrantRows(IReadOnlyList<string[]> rows)
    {
        if (rows[0].Length >= 3 && TaktDownloadName.Matches(rows[0][0], "ui.text.role.label"))
            RequireHeader(rows[0], "ui.text.role.label", "ui.text.menucode.label", "允许");
        else
            RequireHeader(rows[0], "ui.text.rolecode.label", "ui.text.menucode.label", "允许");
        var summary = new TaktImportSummary();
        for (var i = 1; i < rows.Count; i++)
        {
            try
            {
                var row = RequireColumns(rows[i], 3, i + 1);
                var existing = _grantsAll.FirstOrDefault(x =>
                    string.Equals(x.RoleCode, row[0].Trim(), StringComparison.OrdinalIgnoreCase)
                    && string.Equals(x.MenuCode, row[1].Trim(), StringComparison.OrdinalIgnoreCase));
                _grants.CreateSerialTxtRoleMenuAsync(new TaktSerialTxtRoleMenuCreateDto { RoleCode = row[0], MenuCode = row[1], IsGranted = ParseFlag(row[2], "允许") }).GetAwaiter().GetResult();
                if (existing is null)
                    summary.AddInserted();
                else
                    summary.AddUpdated();
            }
            catch (Exception ex)
            {
                summary.AddError(i + 1, ex.Message);
            }
        }

        return summary;
    }

    /// <summary>
    /// 校验导入表头。
    /// </summary>
    /// <param name="header">
    /// 表头行。
    /// </param>
    /// <param name="expected">
    /// 期望列名，按顺序匹配前几列。
    /// </param>
    private static void RequireHeader(string[] header, params string[] expected)
    {
        if (header.Length < expected.Length)
            throw new InvalidOperationException("ui.text.thenumberofimportedheadercolumnsisinsufficient.message");
        for (var i = 0; i < expected.Length; i++)
        {
            if (!TaktDownloadName.Matches(header[i], expected[i]))
                throw new InvalidOperationException("ui.text.importtableheader.message" + (i + 1) + "ui.text.columnshouldbe.fragment" + expected[i] + "。");
        }
    }

    /// <summary>
    /// 校验导入行列数。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    /// <param name="count">
    /// 最少列数。
    /// </param>
    /// <param name="lineNo">
    /// 行号，从 1 起。
    /// </param>
    /// <returns>
    /// 原数据行。
    /// </returns>
    private static string[] RequireColumns(string[] row, int count, int lineNo)
    {
        if (row.Length < count)
            throw new InvalidOperationException(TaktLocalizer.Fill("ui.text.importrowcolumnsshort.invalid", ("row", lineNo.ToString())));
        return row;
    }

    /// <summary>
    /// 写入权限新增或编辑的完整操作日志。
    /// </summary>
    /// <param name="method">
    /// 操作方法名。
    /// </param>
    /// <param name="request">
    /// 入参对象。
    /// </param>
    /// <param name="message">
    /// 结果消息。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    /// <param name="exception">
    /// 失败异常。
    /// </param>
    private void WritePermLog(
        string method,
        object request,
        string message,
        bool success,
        int elapsedMs,
        Exception? exception = null)
    {
        _operLog.Write("perm", method, JsonConvert.SerializeObject(request, JsonOptions), JsonConvert.SerializeObject(new { success, message }, JsonOptions), success ? string.Empty : message, success, elapsedMs, true, _runtime.InitDb, exception);
    }
}

