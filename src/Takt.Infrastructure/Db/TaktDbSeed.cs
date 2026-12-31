// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Db
// 文件名称：TaktDbSeed.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：按独立种子文件写入或更新角色、用户、角色用户、菜单、角色菜单、语言与翻译。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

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
/// 按业务键判断：不存在则插入，已存在则按当前种子更新。
/// 已存在的种子行每次都执行更新并计入更新条数。
/// 种子数据来自 TaktUserRoles、TaktUserSeed、TaktMenuSeed、TaktRoleGrantSeed、TaktCultureSeed、TaktTranslationSeed。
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
    /// 写入或更新种子行。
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
    /// 按种子写入系统菜单。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 按 MenuCode 判断：不存在则插入，已存在则按当前种子更新。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtMenu), 10)]
    private static void SeedCatalog(TaktDbContext db, string userName)
    {
        var existingRows = db.Client.Queryable<TaktSerialTxtMenu>().ToList();
        var byCode = existingRows
            .GroupBy(x => x.MenuCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(item => item.IsDeleted).First(), StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtMenu>();
        var update = new List<TaktSerialTxtMenu>();
        foreach (var item in TaktMenuSeed.Catalog)
        {
            if (byCode.TryGetValue(item.MenuCode, out var row))
            {
                RestoreSeedDeleted(row);
                row.MenuName = item.MenuName;
                row.I18nKey = item.I18nKey;
                row.Icon = item.Icon;
                row.MenuLevel = item.MenuLevel;
                row.MenuPath = item.MenuPath;
                row.IsLeaf = item.IsLeaf;
                row.MenuType = item.MenuType;
                row.Permission = item.Permission;
                row.RoutePath = item.RoutePath;
                row.IsVisible = item.IsVisible;
                row.IsBuiltin = item.IsBuiltin;
                row.SortOrder = item.SortOrder;
                row.IsEnabled = item.IsEnabled;
                StampSeedUpdate(row, userName);
                update.Add(row);
                continue;
            }

            insert.Add(new TaktSerialTxtMenu
            {
                MenuCode = item.MenuCode,
                MenuName = item.MenuName,
                I18nKey = item.I18nKey,
                Icon = item.Icon,
                ParentId = TaktPermCodes.RootParentId,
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
                CreatedBy = userName,
                CreatedIpAddr = TaktActor.CurrentIp
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }

        if (update.Count > 0)
        {
            QueueSeedUpdate(update.Count, () => db.Client.Updateable(update).ExecuteCommand());
        }

        QueueSeedWrite(() => AlignCatalogParents(db));
    }

    /// <summary>
    /// 按当前种子写入菜单的父 Id。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <remarks>
    /// 插入后才能取得父菜单 Id，仅处理种子目录中的菜单编码。
    /// </remarks>
    private static void AlignCatalogParents(TaktDbContext db)
    {
        var rows = db.Client.Queryable<TaktSerialTxtMenu>()
            .Where(x => x.IsDeleted == 0)
            .ToList();
        var byCode = rows
            .GroupBy(x => x.MenuCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
        var idByCode = byCode.ToDictionary(x => x.Key, x => x.Value.Id, StringComparer.OrdinalIgnoreCase);
        var update = new List<TaktSerialTxtMenu>();
        foreach (var item in TaktMenuSeed.Catalog)
        {
            var row = byCode[item.MenuCode];
            var parentId = TaktMenuSeed.ResolveParentId(item, idByCode);
            if (row.ParentId == parentId)
                continue;

            row.ParentId = parentId;
            update.Add(row);
        }

        if (update.Count > 0)
            db.Client.Updateable(update).UpdateColumns(x => new { x.ParentId }).ExecuteCommand();
    }

    /// <summary>
    /// 按角色编码写入种子角色。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// super=超级用户，enduser=终端用户，guest=来宾用户。
    /// 按 RoleCode 判断：不存在则插入，已存在则按当前种子更新。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtRole), 20)]
    private static void SeedRoles(TaktDbContext db, string userName)
    {
        var existingRows = db.Client.Queryable<TaktSerialTxtRole>().ToList();
        var byCode = existingRows
            .GroupBy(x => x.RoleCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(item => item.IsDeleted).First(), StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtRole>();
        var update = new List<TaktSerialTxtRole>();
        foreach (var item in TaktUserRoles.All)
        {
            if (byCode.TryGetValue(item.RoleCode, out var row))
            {
                RestoreSeedDeleted(row);
                row.RoleName = item.RoleName;
                row.IsBuiltin = item.IsBuiltin;
                row.IsEnabled = item.IsEnabled;
                row.SortOrder = item.SortOrder;
                StampSeedUpdate(row, userName);
                update.Add(row);
                continue;
            }

            insert.Add(new TaktSerialTxtRole
            {
                RoleCode = item.RoleCode,
                RoleName = item.RoleName,
                IsBuiltin = item.IsBuiltin,
                IsEnabled = item.IsEnabled,
                SortOrder = item.SortOrder,
                CreatedBy = userName,
                CreatedIpAddr = TaktActor.CurrentIp
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }

        if (update.Count > 0)
        {
            QueueSeedUpdate(update.Count, () => db.Client.Updateable(update).ExecuteCommand());
        }
    }

    /// <summary>
    /// 按用户编码写入种子用户。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 按 UserCode 判断：不存在则插入，已存在则按当前种子更新。
    /// PasswordHash、Avatar 插入时写入空字符串；已存在的行保留用户自己的密码与头像。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtUser), 30)]
    private static void SeedUsers(TaktDbContext db, string userName)
    {
        var existingRows = db.Client.Queryable<TaktSerialTxtUser>().ToList();
        var byCode = existingRows
            .GroupBy(x => x.UserCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(item => item.IsDeleted).First(), StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtUser>();
        var update = new List<TaktSerialTxtUser>();
        foreach (var item in TaktUserSeed.Rows())
        {
            if (byCode.TryGetValue(item.UserCode, out var row))
            {
                RestoreSeedDeleted(row);
                row.UserName = item.UserName;
                row.NickName = item.NickName;
                row.Email = item.Email;
                row.UserType = item.UserType;
                row.IsBuiltin = item.IsBuiltin;
                row.IsEnabled = item.IsEnabled;
                row.SortOrder = item.SortOrder;
                StampSeedUpdate(row, userName);
                update.Add(row);
                continue;
            }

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
                CreatedBy = userName,
                CreatedIpAddr = TaktActor.CurrentIp
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }

        if (update.Count > 0)
        {
            QueueSeedUpdate(update.Count, () => db.Client.Updateable(update).ExecuteCommand());
        }
    }

    /// <summary>
    /// 按用户编码与角色编码写入种子角色用户。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 按 UserCode 与 RoleCode 判断：不存在则插入，已存在则恢复删除并更新。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtUserRole), 40)]
    private static void SeedUserRoles(TaktDbContext db, string userName)
    {
        var existingRows = db.Client.Queryable<TaktSerialTxtUserRole>().ToList();
        var byKey = existingRows
            .GroupBy(x => x.UserCode + "\n" + x.RoleCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(item => item.IsDeleted).First(), StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtUserRole>();
        var update = new List<TaktSerialTxtUserRole>();
        foreach (var item in TaktUserSeed.UserRoles())
        {
            var key = item.UserCode + "\n" + item.RoleCode;
            if (byKey.TryGetValue(key, out var row))
            {
                RestoreSeedDeleted(row);
                StampSeedUpdate(row, userName);
                update.Add(row);
                continue;
            }

            insert.Add(new TaktSerialTxtUserRole
            {
                UserCode = item.UserCode,
                RoleCode = item.RoleCode,
                CreatedBy = userName,
                CreatedIpAddr = TaktActor.CurrentIp
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }

        if (update.Count > 0)
        {
            QueueSeedUpdate(update.Count, () => db.Client.Updateable(update).ExecuteCommand());
        }
    }

    /// <summary>
    /// 为种子角色写入默认权限。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 为 super、enduser、guest 写入当前种子默认权限。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtRoleMenu), 50)]
    private static void SeedDefaultGrants(TaktDbContext db, string userName)
    {
        SeedRoleGrants(db, TaktUserRoles.Super, TaktRoleGrantSeed.SuperCodes(), userName);
        SeedRoleGrants(db, TaktUserRoles.EndUser, TaktRoleGrantSeed.EndUserCodes(), userName);
        SeedRoleGrants(db, TaktUserRoles.Guest, TaktRoleGrantSeed.GuestCodes(), userName);
    }

    /// <summary>
    /// 按角色编码与菜单编码写入默认授予。
    /// </summary>
    /// <remarks>
    /// 不存在则插入，已存在则恢复删除并写入 IsGranted=1。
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
        var existingRows = db.Client.Queryable<TaktSerialTxtRoleMenu>()
            .Where(x => x.RoleCode == roleCode)
            .ToList();
        var byCode = existingRows
            .GroupBy(x => x.MenuCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(item => item.IsDeleted).First(), StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtRoleMenu>();
        var update = new List<TaktSerialTxtRoleMenu>();
        foreach (var code in menuCodes)
        {
            if (byCode.TryGetValue(code, out var row))
            {
                RestoreSeedDeleted(row);
                row.IsGranted = 1;
                StampSeedUpdate(row, createdBy);
                update.Add(row);
                continue;
            }

            insert.Add(new TaktSerialTxtRoleMenu
            {
                RoleCode = roleCode,
                MenuCode = code,
                IsGranted = 1,
                CreatedBy = createdBy,
                CreatedIpAddr = TaktActor.CurrentIp
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }

        if (update.Count > 0)
        {
            QueueSeedUpdate(update.Count, () => db.Client.Updateable(update).ExecuteCommand());
        }
    }

    /// <summary>
    /// 按语言代码写入语言种子行。
    /// </summary>
    /// <remarks>
    /// 按 CultureCode 判断：不存在则插入，已存在则按当前种子更新全部种子字段。
    /// en-US 的 IsDefault=1，其余种子语言 IsDefault=0。
    /// 种子语言按 CultureCode 字母序：en-US、ja-JP、zh-CN、zh-HK。
    /// </remarks>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    [TaktAuthSeed(typeof(TaktSerialTxtCulture), 60)]
    private static void SeedCultures(TaktDbContext db, string userName)
    {
        var existingRows = db.Client.Queryable<TaktSerialTxtCulture>().ToList();
        var byCode = existingRows
            .GroupBy(x => x.CultureCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(item => item.IsDeleted).First(), StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtCulture>();
        var update = new List<TaktSerialTxtCulture>();
        foreach (var item in TaktCultureSeed.Rows())
        {
            if (byCode.TryGetValue(item.CultureCode, out var row))
            {
                RestoreSeedDeleted(row);
                row.CultureName = item.CultureName;
                row.NativeName = item.NativeName;
                row.CultureIcon = item.CultureIcon;
                row.DateFormat = item.DateFormat;
                row.CurrencyCode = item.CurrencyCode;
                row.Calendar = item.Calendar;
                row.IsDefault = item.IsDefault;
                row.IsBuiltin = item.IsBuiltin;
                row.IsEnabled = item.IsEnabled;
                row.SortOrder = item.SortOrder;
                StampSeedUpdate(row, userName);
                update.Add(row);
                continue;
            }

            insert.Add(new TaktSerialTxtCulture
            {
                CultureCode = item.CultureCode,
                CultureName = item.CultureName,
                NativeName = item.NativeName,
                CultureIcon = item.CultureIcon,
                DateFormat = item.DateFormat,
                CurrencyCode = item.CurrencyCode,
                Calendar = item.Calendar,
                IsDefault = item.IsDefault,
                IsBuiltin = item.IsBuiltin,
                IsEnabled = item.IsEnabled,
                SortOrder = item.SortOrder,
                CreatedBy = userName,
                CreatedIpAddr = TaktActor.CurrentIp
            });
        }

        if (insert.Count > 0)
        {
            QueueSeedInsert(insert.Count, () => db.Client.Insertable(insert).ExecuteCommand());
        }

        if (update.Count > 0)
        {
            QueueSeedUpdate(update.Count, () => db.Client.Updateable(update).ExecuteCommand());
        }
    }

    /// <summary>
    /// 按语言代码与翻译键写入翻译种子行。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 按 CultureCode 与 TransKey 判断：不存在则插入，已存在则按当前种子更新。
    /// 已删除的种子翻译恢复后再更新。
    /// 写入前锁表并重查，已存在的键改为更新。
    /// </remarks>
    [TaktAuthSeed(typeof(TaktSerialTxtTranslation), 70)]
    private static void SeedTranslations(TaktDbContext db, string userName)
    {
        var existingRows = db.Client.Queryable<TaktSerialTxtTranslation>().ToList();
        var existing = existingRows
            .GroupBy(x => x.CultureCode + "\n" + x.TransKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.OrderBy(item => item.IsDeleted).First(), StringComparer.OrdinalIgnoreCase);
        var insert = new List<TaktSerialTxtTranslation>();
        var update = new List<TaktSerialTxtTranslation>();
        foreach (var item in TaktTranslationSeed.Rows())
        {
            var key = item.CultureCode + "\n" + item.TransKey;
            if (existing.TryGetValue(key, out var row))
            {
                ApplyTranslationSeed(row, item, userName);
                update.Add(row);
                continue;
            }

            insert.Add(new TaktSerialTxtTranslation
            {
                CultureCode = item.CultureCode,
                TransKey = item.TransKey,
                TransValue = item.TransValue,
                Module = item.Module,
                Description = item.Description,
                SortOrder = item.SortOrder,
                CreatedBy = userName,
                CreatedIpAddr = TaktActor.CurrentIp
            });
        }

        if (insert.Count > 0 || update.Count > 0)
        {
            SeedInserted += insert.Count;
            SeedUpdated += update.Count;
            QueueSeedWrite(() => WriteTranslationSeed(db, insert, update, userName));
        }
    }

    /// <summary>
    /// 锁住翻译表后写入或更新种子翻译。
    /// </summary>
    /// <param name="db">
    /// 数据库上下文。
    /// </param>
    /// <param name="insert">
    /// 计划新增的翻译行。
    /// </param>
    /// <param name="update">
    /// 计划更新的翻译行。
    /// </param>
    /// <param name="userName">
    /// 写入 UpdatedBy 的用户。
    /// </param>
    /// <remarks>
    /// 多开进程时两边都可能判定为缺失。锁表后重查，已存在的键改为按当前种子更新。
    /// </remarks>
    private static void WriteTranslationSeed(
        TaktDbContext db,
        List<TaktSerialTxtTranslation> insert,
        List<TaktSerialTxtTranslation> update,
        string userName)
    {
        db.Client.Ado.BeginTran();
        try
        {
            db.Client.Ado.ExecuteCommand("SELECT TOP (1) 1 FROM [Takt_Wpf_SerialTxt_Translation] WITH (TABLOCKX, HOLDLOCK)");
            if (insert.Count > 0)
            {
                var present = db.Client.Queryable<TaktSerialTxtTranslation>()
                    .ToList()
                    .GroupBy(x => x.CultureCode + "\n" + x.TransKey, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(x => x.Key, x => x.OrderBy(item => item.IsDeleted).First(), StringComparer.OrdinalIgnoreCase);
                var remaining = new List<TaktSerialTxtTranslation>();
                foreach (var row in insert)
                {
                    var key = row.CultureCode + "\n" + row.TransKey;
                    if (!present.TryGetValue(key, out var existing))
                    {
                        remaining.Add(row);
                        continue;
                    }

                    ApplyTranslationSeed(existing, row, userName);
                    update.Add(existing);
                    SeedInserted--;
                    SeedUpdated++;
                }

                if (remaining.Count > 0)
                    db.Client.Insertable(remaining).ExecuteCommand();
            }

            if (update.Count > 0)
                db.Client.Updateable(update).ExecuteCommand();
            db.Client.Ado.CommitTran();
        }
        catch
        {
            db.Client.Ado.RollbackTran();
            throw;
        }
    }

    /// <summary>
    /// 按当前种子改写已有翻译行。
    /// </summary>
    /// <param name="row">
    /// 库中已有翻译行。
    /// </param>
    /// <param name="item">
    /// 当前种子翻译行。
    /// </param>
    /// <param name="userName">
    /// 写入 UpdatedBy 的用户。
    /// </param>
    /// <remarks>
    /// 恢复已删除行，并写入 TransValue、Module、Description、SortOrder。
    /// </remarks>
    private static void ApplyTranslationSeed(TaktSerialTxtTranslation row, TaktSerialTxtTranslation item, string userName)
    {
        RestoreSeedDeleted(row);
        row.TransKey = item.TransKey;
        row.TransValue = item.TransValue;
        row.Module = item.Module;
        row.Description = item.Description;
        row.SortOrder = item.SortOrder;
        StampSeedUpdate(row, userName);
    }

    /// <summary>
    /// 恢复已删除的种子行。
    /// </summary>
    /// <param name="row">
    /// 审计实体。
    /// </param>
    /// <remarks>
    /// IsDeleted：0=未删除，1=已删除。恢复时清空 DeletedBy、DeletedIpAddr、DeletedAt。
    /// </remarks>
    private static void RestoreSeedDeleted(TaktAuditEntityBase row)
    {
        if (row.IsDeleted == 0)
            return;
            row.IsDeleted = 0;
        row.DeletedBy = null;
        row.DeletedIpAddr = null;
        row.DeletedAt = null;
    }

    /// <summary>
    /// 写入种子更新审计字段。
    /// </summary>
    /// <param name="row">
    /// 审计实体。
    /// </param>
    /// <param name="userName">
    /// 更新人。
    /// </param>
    /// <remarks>
    /// 写入 UpdatedBy、UpdatedIpAddr 与 UpdatedAt。
    /// </remarks>
    private static void StampSeedUpdate(TaktAuditEntityBase row, string userName)
    {
        row.UpdatedBy = userName;
        row.UpdatedIpAddr = TaktActor.CurrentIp;
        row.UpdatedAt = DateTime.Now;
    }
}
