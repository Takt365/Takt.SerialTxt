// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Db
// 文件名称：TaktDbSeed.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：按独立种子文件写入缺失的角色、用户、角色用户、菜单、角色菜单、语言与翻译。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Reflection;
using Takt.Models.Constants;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Security;

using Serilog;

namespace Takt.Infrastructure.Db;

/// <summary>
/// SerialTxt 初始化种子写入。
/// </summary>
/// <remarks>
/// 只插入缺失行。
/// 种子数据来自 TaktUserRoles、TaktUserSeed、TaktMenuSeed、TaktRoleGrantSeed、TaktLanguageSeed、TaktTranslationSeed。
/// </remarks>
internal static class TaktDbSeed
{
    /// <summary>
    /// 当前种子步骤新增的记录数。
    /// </summary>
    [ThreadStatic]
    private static int SeedInserted;

    /// <summary>
    /// 当前种子步骤更新的记录数。
    /// </summary>
    [ThreadStatic]
    private static int SeedUpdated;

    /// <summary>
    /// 当前种子步骤待执行的写入。
    /// </summary>
    [ThreadStatic]
    private static List<Action>? SeedWrites;

    /// <summary>
    /// 登记一次种子新增，延后到步骤开始日志之后执行。
    /// </summary>
    /// <param name="count">
    /// 新增条数。
    /// </param>
    /// <param name="write">
    /// 实际写入动作。
    /// </param>
    private static void QueueSeedInsert(int count, Action write)
    {
        SeedInserted += count;
        QueueSeedWrite(write);
    }

    /// <summary>
    /// 登记一次种子更新，延后到步骤开始日志之后执行。
    /// </summary>
    /// <param name="count">
    /// 更新条数。
    /// </param>
    /// <param name="write">
    /// 实际写入动作。
    /// </param>
    private static void QueueSeedUpdate(int count, Action write)
    {
        SeedUpdated += count;
        QueueSeedWrite(write);
    }

    /// <summary>
    /// 登记种子写入动作。
    /// </summary>
    /// <param name="write">
    /// 实际写入动作。
    /// </param>
    private static void QueueSeedWrite(Action write)
    {
        SeedWrites ??= new List<Action>();
        SeedWrites.Add(write);
    }

    /// <summary>
    /// 写入缺失种子行。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    public static void Apply(TaktDbContext db, string userName)
    {
        userName = TaktActor.Stamp(userName);
        foreach (var seed in ScanSeeds())
        {
            SeedInserted = 0;
            SeedUpdated = 0;
            SeedWrites = new List<Action>();
            seed.Method.Invoke(null, [db, userName]);
            Log.Information("种子步骤开始 {Seed} {Inserted}条新增，{Updated}条更新", seed.Method.Name, SeedInserted, SeedUpdated);
            foreach (var write in SeedWrites)
                write();
            SeedWrites = null;
            Log.Information("种子步骤完成 {Seed} {Inserted}条新增，{Updated}条更新", seed.Method.Name, SeedInserted, SeedUpdated);
        }
    }

    /// <summary>
    /// 扫描 Auth 目录实体对应的种子方法。
    /// </summary>
    /// <returns>
    /// 按写入顺序排列的种子方法。
    /// </returns>
    /// <remarks>
    /// 只调用实体属于 Auth 目录的种子方法。没有种子数据的 Auth 实体只建表。
    /// </remarks>
    private static List<(int Order, MethodInfo Method)> ScanSeeds()
    {
        var auth = TaktAuthEntities.Types.ToHashSet();
        return typeof(TaktDbSeed)
            .GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
            .Select(method => (Method: method, Seed: method.GetCustomAttribute<TaktAuthSeedAttribute>()))
            .Where(item => item.Seed is not null && auth.Contains(item.Seed.EntityType))
            .OrderBy(item => item.Seed!.Order)
            .Select(item => (item.Seed!.Order, item.Method))
            .ToList();
    }

    /// <summary>
    /// 写入缺失的系统菜单。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    [TaktAuthSeed(typeof(TaktSerialTxtMenu), 10)]
    private static void SeedCatalog(TaktDbContext db, string userName)
    {
        RemoveAllMenu(db);
        AlignCatalogMenuCodes(db);
        var existing = db.Client.Queryable<TaktSerialTxtMenu>()
            .Select(x => x.MenuCode)
            .ToList()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtMenu>();
        foreach (var item in TaktMenuSeed.Catalog)
        {
            if (existing.Contains(item.MenuCode))
                continue;

            insert.Add(new TaktSerialTxtMenu
            {
                MenuCode = item.MenuCode,
                MenuName = item.MenuName,
                I18nKey = item.I18nKey,
                Icon = item.Icon,
                ParentId = item.MenuLevel <= 1 ? TaktPermCodes.RootParentId : item.ParentId,
                MenuLevel = item.MenuLevel,
                MenuPath = item.MenuPath,
                IsLeaf = item.IsLeaf,
                MenuType = item.MenuType,
                Permission = item.Permission,
                RoutePath = item.RoutePath,
                IsVisible = item.IsVisible,
                IsBuiltin = item.IsBuiltin,
                SortOrder = item.SortOrder,
                IsEnabled = item.IsEnabled,
                CreatedBy = userName
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }

        QueueSeedWrite(() => AlignCatalogParents(db));
        QueueSeedWrite(() => RemoveObsoleteBuiltinMenus(db));
    }

    /// <summary>
    /// 按当前种子写入目录行与角色菜单的菜单编码。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <remarks>
    /// 按权限编码或排序号匹配种子目录行，写入当前菜单编码与 MenuPath。
    /// </remarks>
    private static void AlignCatalogMenuCodes(TaktDbContext db)
    {
        var rows = db.Client.Queryable<TaktSerialTxtMenu>().ToList();
        var codes = rows
            .Select(x => x.MenuCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var byPermission = rows
            .Where(x => !string.IsNullOrWhiteSpace(x.Permission))
            .GroupBy(x => x.Permission, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.ToList(), StringComparer.OrdinalIgnoreCase);
        foreach (var item in TaktMenuSeed.Catalog)
        {
            TaktSerialTxtMenu? row = null;
            if (codes.Contains(item.MenuCode))
            {
                row = rows.FirstOrDefault(x => string.Equals(x.MenuCode, item.MenuCode, StringComparison.OrdinalIgnoreCase));
            }
            else if (byPermission.TryGetValue(item.Permission, out var matches) && matches.Count == 1)
            {
                row = matches[0];
            }
            else
            {
                var sortMatches = rows.Where(x => x.IsBuiltin == 1 && x.SortOrder == item.SortOrder).ToList();
                if (sortMatches.Count == 1)
                    row = sortMatches[0];
            }

            if (row is not null && !string.Equals(row.MenuCode, item.MenuCode, StringComparison.OrdinalIgnoreCase))
            {
                var oldCode = row.MenuCode;
                row.MenuCode = item.MenuCode;
                db.Client.Updateable(row).UpdateColumns(x => new { x.MenuCode }).ExecuteCommand();
                db.Client.Updateable<TaktSerialTxtRoleMenu>()
                    .SetColumns(x => x.MenuCode == item.MenuCode)
                    .Where(x => x.MenuCode == oldCode)
                    .ExecuteCommand();
                codes.Remove(oldCode);
                codes.Add(item.MenuCode);
            }

            if (row is null)
                continue;
            if (string.Equals(row.MenuPath, item.MenuPath, StringComparison.Ordinal))
                continue;

            row.MenuPath = item.MenuPath;
            db.Client.Updateable(row).UpdateColumns(x => new { x.MenuPath }).ExecuteCommand();
        }
    }

    /// <summary>
    /// 去掉当前目录以外的内置菜单及其角色菜单授予。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <remarks>
    /// 只删除 IsBuiltin=1 且菜单编码不在当前种子目录中的行。
    /// 用户自建菜单保留。
    /// </remarks>
    private static void RemoveObsoleteBuiltinMenus(TaktDbContext db)
    {
        var catalogCodes = TaktMenuSeed.Catalog
            .Select(x => x.MenuCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var obsolete = db.Client.Queryable<TaktSerialTxtMenu>()
            .Where(x => x.IsBuiltin == 1)
            .ToList()
            .Where(x => !catalogCodes.Contains(x.MenuCode))
            .Select(x => x.MenuCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (obsolete.Count == 0)
            return;

        db.Client.Deleteable<TaktSerialTxtRoleMenu>()
            .Where(x => obsolete.Contains(x.MenuCode))
            .ExecuteCommand();
        db.Client.Deleteable<TaktSerialTxtMenu>()
            .Where(x => x.IsBuiltin == 1 && obsolete.Contains(x.MenuCode))
            .ExecuteCommand();
    }

    /// <summary>
    /// 去掉全部菜单行及其角色菜单授予。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <remarks>
    /// 当前目录没有全部菜单。顶级菜单父 Id 为 1。
    /// </remarks>
    private static void RemoveAllMenu(TaktDbContext db)
    {
        db.Client.Deleteable<TaktSerialTxtRoleMenu>()
            .Where(x => x.MenuCode == "ALL")
            .ExecuteCommand();
        db.Client.Deleteable<TaktSerialTxtMenu>()
            .Where(x => x.MenuCode == "ALL" || x.Permission == "*")
            .ExecuteCommand();
    }

    /// <summary>
    /// 按当前种子写入目录行的父 Id 与层级。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <remarks>
    /// 仅处理种子目录中的菜单编码，写入当前 ParentId、MenuLevel 与 MenuPath。
    /// </remarks>
    private static void AlignCatalogParents(TaktDbContext db)
    {
        var rows = db.Client.Queryable<TaktSerialTxtMenu>().ToList();
        var idByCode = rows
            .GroupBy(x => x.MenuCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().Id, StringComparer.OrdinalIgnoreCase);
        var update = new List<TaktSerialTxtMenu>();
        foreach (var item in TaktMenuSeed.Catalog)
        {
            var row = rows.FirstOrDefault(x => string.Equals(x.MenuCode, item.MenuCode, StringComparison.OrdinalIgnoreCase));
            if (row is null)
                continue;

            var parentId = TaktMenuSeed.ResolveParentId(item, idByCode);
            if (row.ParentId == parentId
                && row.MenuLevel == item.MenuLevel
                && string.Equals(row.MenuPath, item.MenuPath, StringComparison.Ordinal)
                && row.IsVisible == item.IsVisible
                && string.Equals(row.MenuName, item.MenuName, StringComparison.Ordinal)
                && string.Equals(row.MenuType, item.MenuType, StringComparison.Ordinal)
                && string.Equals(row.Permission, item.Permission, StringComparison.Ordinal)
                && string.Equals(row.I18nKey, item.I18nKey, StringComparison.Ordinal)
                && row.SortOrder == item.SortOrder
                && row.IsLeaf == item.IsLeaf
                && string.Equals(row.RoutePath, item.RoutePath, StringComparison.Ordinal))
                continue;

            row.ParentId = parentId;
            row.MenuLevel = item.MenuLevel;
            row.MenuPath = item.MenuPath;
            row.IsVisible = item.IsVisible;
            row.MenuName = item.MenuName;
            row.MenuType = item.MenuType;
            row.Permission = item.Permission;
            row.I18nKey = item.I18nKey;
            row.SortOrder = item.SortOrder;
            row.IsLeaf = item.IsLeaf;
            row.RoutePath = item.RoutePath;
            update.Add(row);
        }

        if (update.Count > 0)
            db.Client.Updateable(update).UpdateColumns(x => new { x.ParentId, x.MenuLevel, x.MenuPath, x.IsVisible, x.MenuName, x.MenuType, x.Permission, x.I18nKey, x.SortOrder, x.IsLeaf, x.RoutePath }).ExecuteCommand();
    }

    /// <summary>
    /// 写入缺失的种子角色。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// super=超级用户，enduser=终端用户，guest=来宾用户。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtRole), 20)]
    private static void SeedRoles(TaktDbContext db, string userName)
    {
        var existing = db.Client.Queryable<TaktSerialTxtRole>()
            .Select(x => x.RoleCode)
            .ToList()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtRole>();
        foreach (var item in TaktUserRoles.All)
        {
            if (!existing.Contains(item.RoleCode))
            {
                insert.Add(new TaktSerialTxtRole
                {
                    RoleCode = item.RoleCode,
                    RoleName = item.RoleName,
                    IsBuiltin = item.IsBuiltin,
                    IsEnabled = item.IsEnabled,
                    SortOrder = item.SortOrder,
                    CreatedBy = userName
                });
            }
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }
    }

    /// <summary>
    /// 写入缺失的种子用户。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 已存在的用户名不重复插入。
    /// PasswordHash、Avatar 只在插入时写入空字符串占位。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtUser), 30)]
    private static void SeedUsers(TaktDbContext db, string userName)
    {
        var existing = db.Client.Queryable<TaktSerialTxtUser>()
            .ToList();
        var byName = existing.ToDictionary(x => x.UserCode, StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtUser>();
        foreach (var item in TaktUserSeed.Rows())
        {
            if (byName.ContainsKey(item.UserCode))
                continue;

            insert.Add(new TaktSerialTxtUser
            {
                UserCode = item.UserCode,
                UserName = item.UserName,
                NickName = item.NickName,
                Email = item.Email,
                UserType = item.UserType,
                PasswordHash = item.PasswordHash,
                Avatar = item.Avatar,
                IsBuiltin = item.IsBuiltin,
                IsEnabled = item.IsEnabled,
                SortOrder = item.SortOrder,
                CreatedBy = userName
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }
    }

    /// <summary>
    /// 写入缺失的种子角色用户。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    [TaktAuthSeed(typeof(TaktSerialTxtUserRole), 40)]
    private static void SeedUserRoles(TaktDbContext db, string userName)
    {
        var existing = db.Client.Queryable<TaktSerialTxtUserRole>()
            .ToList()
            .Select(x => x.UserCode + "\n" + x.RoleCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtUserRole>();
        foreach (var item in TaktUserSeed.UserRoles())
        {
            if (existing.Contains(item.UserCode + "\n" + item.RoleCode))
                continue;
            insert.Add(new TaktSerialTxtUserRole
            {
                UserCode = item.UserCode,
                RoleCode = item.RoleCode,
                CreatedBy = userName
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }
    }

    /// <summary>
    /// 为尚未有授予的角色写入默认权限。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    [TaktAuthSeed(typeof(TaktSerialTxtRoleMenu), 50)]
    private static void SeedDefaultGrants(TaktDbContext db, string userName)
    {
        SeedRoleGrants(db, TaktUserRoles.Super, TaktRoleGrantSeed.Super, userName);
        SeedRoleGrants(db, TaktUserRoles.EndUser, TaktRoleGrantSeed.EndUserCodes(), userName);
        SeedRoleGrants(db, TaktUserRoles.Guest, TaktRoleGrantSeed.Guest, userName);
    }

    /// <summary>
    /// 写入角色缺失的默认菜单编码。
    /// </summary>
    /// <remarks>
    /// 已存在的角色菜单行不覆盖。
    /// </remarks>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="menuCodes">
    /// 菜单编码。
    /// </param>
    /// <param name="createdBy">
    /// 创建人。
    /// </param>
    private static void SeedRoleGrants(TaktDbContext db, string roleCode, IReadOnlyList<string> menuCodes, string createdBy)
    {
        var existing = db.Client.Queryable<TaktSerialTxtRoleMenu>()
            .Where(x => x.RoleCode == roleCode)
            .Select(x => x.MenuCode)
            .ToList()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var insert = menuCodes
            .Where(code => !existing.Contains(code))
            .Select(code => new TaktSerialTxtRoleMenu
            {
                RoleCode = roleCode,
                MenuCode = code,
                IsGranted = 1,
                CreatedBy = createdBy
            }).ToList();

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }
    }

    /// <summary>
    /// 写入缺失的语言种子行，并按种子同步已有行的 IsDefault 与 SortOrder。
    /// </summary>
    /// <remarks>
    /// 已存在的种子语言同步 IsDefault 与 SortOrder。
    /// en-US 的 IsDefault=1，其余种子语言 IsDefault=0。
    /// 种子语言按 LanguageCode 字母序：en-US、ja-JP、zh-CN、zh-HK。
    /// </remarks>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    [TaktAuthSeed(typeof(TaktSerialTxtLanguage), 60)]
    private static void SeedLanguages(TaktDbContext db, string userName)
    {
        var existingRows = db.Client.Queryable<TaktSerialTxtLanguage>()
            .Where(x => x.IsDeleted == 0)
            .ToList();
        var insert = new List<TaktSerialTxtLanguage>();
        foreach (var item in TaktLanguageSeed.Rows())
        {
            var row = existingRows.FirstOrDefault(x =>
                string.Equals(x.LanguageCode, item.LanguageCode, StringComparison.OrdinalIgnoreCase));
            if (row is null)
            {
                insert.Add(new TaktSerialTxtLanguage
                {
                    LanguageCode = item.LanguageCode,
                    LanguageName = item.LanguageName,
                    NativeName = item.NativeName,
                    LanguageIcon = item.LanguageIcon,
                    IsDefault = item.IsDefault,
                    IsBuiltin = item.IsBuiltin,
                    IsEnabled = item.IsEnabled,
                    SortOrder = item.SortOrder,
                    CreatedBy = userName
                });
                continue;
            }

            if (row.IsDefault == item.IsDefault && row.SortOrder == item.SortOrder)
                continue;
            row.IsDefault = item.IsDefault;
            row.SortOrder = item.SortOrder;
            row.UpdatedBy = userName;
            row.UpdatedAt = DateTime.Now;
            var languageRow = row;
            QueueSeedUpdate(1, () => db.Client.Updateable(languageRow).ExecuteCommand());
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }
    }

    /// <summary>
    /// 写入缺失的翻译种子行，并改写仍由种子维护的已有译文。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 翻译页改过的行保持不动。
    /// 译文为空、仍等于键名、仍是简体原文，或启动种子写过的行，按当前种子改写。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtTranslation), 70)]
    private static void SeedTranslations(TaktDbContext db, string userName)
    {
        var existingRows = db.Client.Queryable<TaktSerialTxtTranslation>().ToList();
        var existing = existingRows
            .Where(x => x.IsDeleted == 0)
            .GroupBy(x => x.LanguageCode + "\n" + x.TransKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        var deleted = existingRows
            .Where(x => x.IsDeleted != 0)
            .GroupBy(x => x.LanguageCode + "\n" + x.TransKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        var zhSeed = TaktTranslationSeed.Rows()
            .Where(x => string.Equals(x.LanguageCode, "zh-CN", StringComparison.OrdinalIgnoreCase))
            .GroupBy(x => x.TransKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().TransValue, StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtTranslation>();
        var update = new List<TaktSerialTxtTranslation>();
        foreach (var item in TaktTranslationSeed.Rows())
        {
            var key = item.LanguageCode + "\n" + item.TransKey;
            if (!existing.TryGetValue(key, out var row))
            {
                if (deleted.TryGetValue(key, out var restored))
                {
                    restored.IsDeleted = 0;
                    restored.DeletedBy = null;
                    restored.DeletedAt = null;
                    restored.TransKey = item.TransKey;
                    restored.TransValue = item.TransValue;
                    restored.Module = item.Module;
                    restored.Description = item.Description;
                    restored.UpdatedBy = userName;
                    restored.UpdatedAt = DateTime.Now;
                    update.Add(restored);
                    existing[key] = restored;
                    continue;
                }

                insert.Add(new TaktSerialTxtTranslation
                {
                    LanguageCode = item.LanguageCode,
                    TransKey = item.TransKey,
                    TransValue = item.TransValue,
                    Module = item.Module,
                    Description = item.Description,
                    SortOrder = item.SortOrder,
                    CreatedBy = userName
                });
                continue;
            }

            if (!ShouldRefreshSeedTranslation(
                    item.LanguageCode,
                    item.TransKey,
                    row.TransValue,
                    item.TransValue,
                    row.CreatedBy,
                    row.UpdatedBy,
                    userName,
                    zhSeed))
                continue;
            row.TransValue = item.TransValue;
            row.Module = item.Module;
            row.Description = item.Description;
            row.UpdatedBy = userName;
            row.UpdatedAt = DateTime.Now;
            update.Add(row);
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }
        if (update.Count > 0)
            QueueSeedUpdate(update.Count, () => db.Client.Updateable(update).ExecuteCommand());
    }

    /// <summary>
    /// 判断已有翻译是否仍可由种子改写。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="currentValue">
    /// 库中当前译文。
    /// </param>
    /// <param name="seedValue">
    /// 当前种子译文。
    /// </param>
    /// <param name="createdBy">
    /// 创建人。
    /// </param>
    /// <param name="updatedBy">
    /// 更新人。
    /// </param>
    /// <param name="seedUser">
    /// 本次种子写入人。
    /// </param>
    /// <param name="zhSeed">
    /// 简体种子原文。
    /// </param>
    /// <returns>
    /// 仍由种子维护且与当前种子不同时为 true。
    /// </returns>
    /// <remarks>
    /// 译文已等于当前种子时返回 false。
    /// 译文为空、仍等于翻译键或仍含 ui.text. 时返回 true。
    /// 用户在翻译页改过的行返回 false。
    /// </remarks>
    private static bool ShouldRefreshSeedTranslation(
        string languageCode,
        string transKey,
        string? currentValue,
        string seedValue,
        string? createdBy,
        string? updatedBy,
        string seedUser,
        IReadOnlyDictionary<string, string> zhSeed)
    {
        if (string.Equals(currentValue, seedValue, StringComparison.Ordinal))
            return false;
        if (TaktStringHelper.IsNullOrWhiteSpace(currentValue))
            return true;
        if (string.Equals(currentValue, transKey, StringComparison.Ordinal)
            || currentValue.Contains("ui.text.", StringComparison.Ordinal))
            return true;
        if (!string.Equals(languageCode, "zh-CN", StringComparison.OrdinalIgnoreCase)
            && zhSeed.TryGetValue(transKey, out var zh)
            && string.Equals(currentValue, zh, StringComparison.Ordinal))
            return true;
        return IsSeedOwnedTranslation(createdBy, updatedBy, seedUser);
    }

    /// <summary>
    /// 判断翻译行是否仍由启动种子维护。
    /// </summary>
    /// <param name="createdBy">
    /// 创建人。
    /// </param>
    /// <param name="updatedBy">
    /// 更新人。
    /// </param>
    /// <param name="seedUser">
    /// 本次种子写入人。
    /// </param>
    /// <returns>
    /// 尚未被登录用户改过时为 true。
    /// </returns>
    /// <remarks>
    /// 启动种子在登录前写入，审计名只有域/系统用户。
    /// 翻译页保存后更新人为应用用户:域/系统用户。
    /// </remarks>
    private static bool IsSeedOwnedTranslation(string? createdBy, string? updatedBy, string seedUser)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(updatedBy))
            return true;
        if (string.Equals(updatedBy, createdBy, StringComparison.OrdinalIgnoreCase))
            return true;
        if (string.Equals(updatedBy, seedUser, StringComparison.OrdinalIgnoreCase))
            return true;
        return updatedBy.IndexOf(':') < 0;
    }

}
