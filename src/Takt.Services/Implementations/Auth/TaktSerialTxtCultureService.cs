// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtCultureService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：当前语言与语言信息维护。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using Serilog;
using SqlSugar;
using System.Globalization;
using System.Linq.Expressions;
using System.Xml;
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
/// 语言服务。
/// </summary>
/// <remarks>
/// 默认 en-US。启动时优先读取运行目录 TaktCulture.xml 中用户上次选择的语言，没有则按本机信息 OsUiCulture（CultureInfo.InstalledUICulture）选定当前语言。
/// 用户切换写入运行目录 TaktCulture.xml，下次启动读取该文件。
/// 加载失败时本次会话保持已选定语言，没有则按系统界面语言选定。
/// 语言种子由与 InitDb 平级的 Seed 写入。
/// </remarks>
public sealed class TaktSerialTxtCultureService : ITaktSerialTxtCultureService
{
    /// <summary>
    /// 系统语言无法对应时的回退语言代码。
    /// </summary>
    /// <remarks>
    /// en-US。
    /// </remarks>
    internal const string DefaultCulture = "en-US";

    /// <summary>
    /// 翻译种子原文语言。
    /// </summary>
    /// <remarks>
    /// zh-CN。缺译文时回落 DefaultCulture。
    /// </remarks>
    internal const string SourceTextCulture = "zh-CN";

    /// <summary>
    /// 语言配置文件名。
    /// </summary>
    internal const string PersistFileName = "TaktCulture.xml";

    private readonly object _gate = new();
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private List<TaktSerialTxtCulture> _cultures = [];
    private string _currentUser = string.Empty;
    private string? _osUiCulture;
    /// <summary>
    /// 登录前是否已装入种子或数据库语言信息。
    /// </summary>
    private bool _localCatalogPrepared;
    /// <summary>
    /// 本次进程是否已由用户手动切换语言。
    /// </summary>
    private bool _userChosenThisSession;

    /// <summary>
    /// 构造语言服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置，含 Database:DbType。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <remarks>
    /// 构造时即按系统界面语言选定当前语言，后续取译文只使用该语言。
    /// </remarks>
    public TaktSerialTxtCultureService(ITaktRepository<TaktSerialTxtCulture> repository, TaktDbOptions dbOptions, ITaktDbContext dbContext)
    {
        _serialTxtCultureRepository = repository ?? throw new ArgumentNullException(nameof(repository));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        PrepareLocalCatalog(CultureInfo.InstalledUICulture.Name);
    }

    /// <summary>
    /// 当前语言代码。
    /// </summary>
    public string CurrentCulture { get; private set; } = DefaultCulture;

    /// <summary>
    /// 当前语言变更。
    /// </summary>
    public event EventHandler? CultureChanged;

    /// <summary>
    /// 登录前加载内置语言信息，并按当前系统界面语言选定当前语言。
    /// </summary>
    /// <remarks>
    /// 仅在语言信息尚未从数据库加载时使用种子 en-US / ja-JP / zh-CN / zh-HK。
    /// osUiCulture 来自本机信息 OsUiCulture，对应 CultureInfo.InstalledUICulture。
    /// 用户尚未在本次进程切换语言时，每次调用都重新核对系统界面语言。
    /// 登录页选定的语言在随后 EnsureAndLoad 中保留。
    /// </remarks>
    /// <param name="osUiCulture">
    /// 操作系统界面语言。
    /// </param>
    public void PrepareLocalCatalog(string? osUiCulture)
    {
        if (!TaktStringHelper.IsNullOrWhiteSpace(osUiCulture))
            _osUiCulture = osUiCulture.Trim();
        else if (TaktStringHelper.IsNullOrWhiteSpace(_osUiCulture))
            _osUiCulture = CultureInfo.InstalledUICulture.Name;

        var changed = false;
        lock (_gate)
        {
            if (!_localCatalogPrepared)
            {
                _cultures = TaktCultureSeed.Rows().ToList();
                _localCatalogPrepared = true;
            }

            if (!_userChosenThisSession)
            {
                var next = ResolveCurrent(_cultures);
                changed = !string.Equals(CurrentCulture, next, StringComparison.OrdinalIgnoreCase);
                CurrentCulture = next;
            }
        }

        ApplyCulture(CurrentCulture);
        if (changed)
            CultureChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// 建表、加载语言信息；已选定且仍是否启用的语言保留，否则按系统界面语言选定。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="osUiCulture">
    /// 操作系统界面语言。
    /// </param>
    public void EnsureAndLoad(string userName, string? osUiCulture)
    {
        _osUiCulture = osUiCulture;
        _currentUser = userName.Trim();
        try
        {
            var db = _dbContext;
            db.EnsureLogTables();
            var rows = _serialTxtCultureRepository.GetListAsync(x => x.IsDeleted == 0, x => x.SortOrder, false).GetAwaiter().GetResult();
            var previous = CurrentCulture;
            lock (_gate)
            {
                var keepPrevious = _localCatalogPrepared;
                _cultures = rows;
                var enabledPrevious = rows.FirstOrDefault(x =>
                    x.IsEnabled != 0
                    && string.Equals(x.CultureCode, previous, StringComparison.OrdinalIgnoreCase));
                CurrentCulture = keepPrevious && enabledPrevious is not null
                    ? enabledPrevious.CultureCode
                    : ResolveCurrent(rows);
                _localCatalogPrepared = true;
            }

            ApplyCulture(CurrentCulture);
            if (!string.Equals(previous, CurrentCulture, StringComparison.OrdinalIgnoreCase))
                CultureChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "语言表加载失败，本次会话保持当前语言");
            lock (_gate)
            {
                if (!_localCatalogPrepared)
                {
                    _cultures = TaktCultureSeed.Rows().ToList();
                    CurrentCulture = ResolveCurrent(_cultures);
                    _localCatalogPrepared = true;
                }
            }

            ApplyCulture(CurrentCulture);
        }
    }

    /// <summary>
    /// 是否启用中的语言信息。
    /// </summary>
    /// <returns>
    /// 已是否启用语言。
    /// </returns>
    private IReadOnlyList<TaktSerialTxtCultureDto> ListCultures()
    {
        lock (_gate)
            return _cultures.Where(x => x.IsEnabled != 0).Adapt<List<TaktSerialTxtCultureDto>>();
    }

    /// <summary>
    /// 未删除的全部语言信息，含停用项。
    /// </summary>
    /// <returns>
    /// 语言行。
    /// </returns>
    private IReadOnlyList<TaktSerialTxtCultureDto> ListAllCultures()
    {
        lock (_gate)
            return _cultures.Adapt<List<TaktSerialTxtCultureDto>>();
    }

    /// <summary>
    /// 按语言代码取语言信息行。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 匹配行；没有则为 null。
    /// </returns>
    private TaktSerialTxtCultureDto? GetByCode(string cultureCode)
    {
        var code = cultureCode.Trim();
        lock (_gate)
        {
            var row = _cultures.FirstOrDefault(x =>
                string.Equals(x.CultureCode, code, StringComparison.OrdinalIgnoreCase));
            return row is null ? null : row.Adapt<TaktSerialTxtCultureDto>();
        }
    }

    /// <summary>
    /// 切换当前语言。代码必须是已是否启用语言。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    public void SetCurrentCulture(string cultureCode)
    {
        var row = GetByCode(cultureCode);
        if (row is null || row.IsEnabled == 0)
            throw new InvalidOperationException("ui.text.culturenotavailable.message" + cultureCode);
        var changed = !string.Equals(CurrentCulture, row.CultureCode, StringComparison.OrdinalIgnoreCase);
        CurrentCulture = row.CultureCode;
        _userChosenThisSession = true;
        ApplyCulture(CurrentCulture);
        TrySavePersisted(CurrentCulture);
        if (changed)
            CultureChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// 写入或更新一条语言。
    /// </summary>
    /// <param name="culture">
    /// 语言行。
    /// </param>
    private void SaveCulture(TaktSerialTxtCultureDto culture)
    {
        var code = culture.CultureCode.Trim();
        var name = culture.CultureName.Trim();
        if (code.Length == 0 || name.Length == 0)
            throw new InvalidOperationException("ui.text.culturecodeandnamecannotbeempty.required");
        if (!TaktRegexHelper.IsCultureCode(code))
            throw new InvalidOperationException("ui.text.culturecode.invalid");
        if (!TaktRegexHelper.IsCultureName(name))
            throw new InvalidOperationException("ui.text.culturename.invalid");

        if (culture.IsEnabled == 0)
            EnsureEnabledRemaining(code);

        var db = _dbContext;
        db.EnsureLogTables();
        var existing = _serialTxtCultureRepository.GetListAsync(x => x.CultureCode == code, true).GetAwaiter().GetResult().FirstOrDefault();
        var currentMax = _serialTxtCultureRepository.GetMaxIntAsync(x => true, x => x.SortOrder, true).GetAwaiter().GetResult();
        if (existing is null)
        {
            _serialTxtCultureRepository.CreateAsync(new TaktSerialTxtCulture
            {
                CultureCode = code,
                CultureName = name,
                NativeName = culture.NativeName,
                CultureIcon = culture.CultureIcon,
                DateFormat = culture.DateFormat,
                CurrencyCode = culture.CurrencyCode,
                Calendar = culture.Calendar,
                IsDefault = culture.IsDefault,
                IsBuiltin = culture.IsBuiltin,
                IsEnabled = culture.IsEnabled,
                SortOrder = TaktSortOrder.Next(currentMax),
                ExtField = culture.ExtField,
                Remark = culture.Remark,
                CreatedBy = TaktActor.Stamp(_currentUser)
            }).GetAwaiter().GetResult();
        }
        else
        {
            existing.CultureName = name;
            existing.NativeName = culture.NativeName;
            existing.CultureIcon = culture.CultureIcon;
            existing.DateFormat = culture.DateFormat;
            existing.CurrencyCode = culture.CurrencyCode;
            existing.Calendar = culture.Calendar;
            existing.IsDefault = culture.IsDefault;
            existing.IsEnabled = culture.IsEnabled;
            existing.IsDeleted = 0;
            existing.DeletedBy = null;
            existing.DeletedAt = null;
            existing.SortOrder = TaktSortOrder.KeepOrNext(existing.SortOrder, currentMax);
            existing.ApplyBaseFields(culture.ExtField, culture.Remark);
            existing.UpdatedBy = TaktActor.Stamp(_currentUser);
            existing.UpdatedAt = DateTime.Now;
            _serialTxtCultureRepository.UpdateAsync(existing).GetAwaiter().GetResult();
        }

        if (culture.IsDefault != 0)
            ClearOtherDefaults(code);

        EnsureAndLoad(_currentUser, CurrentCulture);
    }

    /// <summary>
    /// 软删除一条语言。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <remarks>
    /// 内置语言不能删除。删除当前语言后回退到仍启用的语言。
    /// </remarks>
    private void DeleteCulture(string cultureCode)
    {
        var code = cultureCode.Trim();
        if (code.Length == 0)
            throw new InvalidOperationException("ui.text.culturecodecannotbeempty.required");

        var db = _dbContext;
        db.EnsureLogTables();
        var existing = _serialTxtCultureRepository.FirstAsync(x => x.IsDeleted == 0 && x.CultureCode == code).GetAwaiter().GetResult()
            ?? throw new InvalidOperationException("ui.text.culturedoesnotexist.message" + code);
        if (existing.IsBuiltin != 0)
            throw new InvalidOperationException("ui.text.builtinculturescannotbedeleted.message");
        EnsureEnabledRemaining(code);

        existing.IsDeleted = 1;
        existing.DeletedBy = TaktActor.Stamp(_currentUser);
        existing.DeletedAt = DateTime.Now;
        existing.UpdatedBy = existing.DeletedBy;
        existing.UpdatedAt = existing.DeletedAt;
        _serialTxtCultureRepository.UpdateAsync(existing).GetAwaiter().GetResult();
        EnsureAndLoad(_currentUser, CurrentCulture);
    }

    /// <summary>
    /// 确认除指定语言外仍有启用语言。
    /// </summary>
    /// <param name="exceptCode">
    /// 即将停用或删除的语言代码。
    /// </param>
    private void EnsureEnabledRemaining(string exceptCode)
    {
        lock (_gate)
        {
            if (_cultures.Any(x =>
                    x.IsEnabled != 0
                    && !string.Equals(x.CultureCode, exceptCode, StringComparison.OrdinalIgnoreCase)))
                return;
        }

        throw new InvalidOperationException("ui.text.keepatleastoneenabledculture.message");
    }

    /// <summary>
    /// 取消其他语言的默认标记。
    /// </summary>
    /// <param name="keepCode">
    /// 保留默认的语言代码。
    /// </param>
    private void ClearOtherDefaults(string keepCode)
    {
        var others = _serialTxtCultureRepository.GetListAsync(x => x.IsDeleted == 0 && x.IsDefault != 0 && x.CultureCode != keepCode).GetAwaiter().GetResult();
        foreach (var row in others)
        {
            row.IsDefault = 0;
            row.UpdatedBy = TaktActor.Stamp(_currentUser);
            row.UpdatedAt = DateTime.Now;
        }

        if (others.Count > 0)
            _serialTxtCultureRepository.UpdateRangeAsync(others).GetAwaiter().GetResult();
    }

    /// <summary>
    /// 按当前系统界面语言与是否启用语言信息选定当前语言。
    /// </summary>
    /// <param name="rows">
    /// 语言信息。
    /// </param>
    /// <returns>
    /// 当前语言代码。
    /// </returns>
    /// <remarks>
    /// 启动语言优先读取运行目录 TaktCulture.xml 中用户上次选择的语言，没有则按本机信息 OsUiCulture 选定。
    /// </remarks>
    private string ResolveCurrent(IReadOnlyList<TaktSerialTxtCulture> rows)
    {
        var enabled = rows.Where(x => x.IsEnabled != 0).ToList();
        return TryReadPersistedCulture(enabled) ?? MapOsCulture(enabled);
    }

    /// <summary>
    /// 读取运行目录 TaktCulture.xml 中用户上次选择的语言。
    /// </summary>
    /// <param name="enabled">
    /// 已启用语言。
    /// </param>
    /// <returns>
    /// 匹配的语言代码；没有记录或记录无效时为 null。
    /// </returns>
    private string? TryReadPersistedCulture(IReadOnlyList<TaktSerialTxtCulture> enabled)
    {
        try
        {
            if (!File.Exists(PersistPath))
                return null;
            var doc = new XmlDocument();
            doc.Load(PersistPath);
            var code = doc.SelectSingleNode("/Root/Culture/@Code")?.Value?.Trim();
            if (string.IsNullOrWhiteSpace(code))
                return null;
            return enabled.FirstOrDefault(x =>
                string.Equals(x.CultureCode, code, StringComparison.OrdinalIgnoreCase))?.CultureCode;
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "读取语言偏好失败 Path={Path}", PersistPath);
            return null;
        }
    }

    /// <summary>
    /// 把当前 Culture 的界面文案、日期格式、货币与历法同步到线程区域。
    /// </summary>
    /// <param name="cultureCode">
    /// Culture 代码。
    /// </param>
    /// <remarks>
    /// 界面文案以 CurrentCulture 为准。同时套用该 Culture 的 DateFormat、CurrencyCode 与 Calendar。
    /// </remarks>
    private void ApplyCulture(string cultureCode)
    {
        try
        {
            string? dateFormat = null;
            string? currencyCode = null;
            string? calendar = null;
            lock (_gate)
            {
                var row = _cultures.FirstOrDefault(x =>
                    string.Equals(x.CultureCode, cultureCode, StringComparison.OrdinalIgnoreCase));
                if (row is not null)
                {
                    dateFormat = row.DateFormat;
                    currencyCode = row.CurrencyCode;
                    calendar = row.Calendar;
                }
            }

            TaktCultureFormat.Apply(cultureCode, dateFormat, currencyCode, calendar);
        }
        catch (CultureNotFoundException ex)
        {
            Log.Debug(ex, "同步 Culture 格式失败 Culture={Culture}", cultureCode);
        }
        catch (ArgumentException ex)
        {
            Log.Debug(ex, "同步 Culture 格式失败 Culture={Culture}", cultureCode);
        }
    }

    /// <summary>
    /// 把系统界面语言映射到已启用语言。
    /// </summary>
    /// <param name="enabled">
    /// 已启用语言。
    /// </param>
    /// <returns>
    /// 对应语言代码。
    /// </returns>
    /// <remarks>
    /// 系统语言取本机信息同一来源：CultureInfo.InstalledUICulture。
    /// zh-CN / zh-Hans 对应 zh-CN；zh-HK / zh-TW / zh-MO / zh-Hant 对应 zh-HK；ja 对应 ja-JP；en 对应 en-US。
    /// </remarks>
    private string MapOsCulture(IReadOnlyList<TaktSerialTxtCulture> enabled)
    {
        var os = TaktStringHelper.IsNullOrWhiteSpace(_osUiCulture)
            ? CultureInfo.InstalledUICulture.Name
            : _osUiCulture.Trim();
        var exact = enabled.FirstOrDefault(x =>
            string.Equals(x.CultureCode, os, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
            return exact.CultureCode;

        var preferred = PreferCulture(os);
        var mapped = enabled.FirstOrDefault(x =>
            string.Equals(x.CultureCode, preferred, StringComparison.OrdinalIgnoreCase));
        if (mapped is not null)
            return mapped.CultureCode;

        var fallback = enabled.FirstOrDefault(x =>
            string.Equals(x.CultureCode, DefaultCulture, StringComparison.OrdinalIgnoreCase))
            ?? enabled.FirstOrDefault();
        return fallback?.CultureCode ?? DefaultCulture;
    }

    /// <summary>
    /// 把系统区域名称归到应用支持的语言代码。
    /// </summary>
    /// <param name="osUiCulture">
    /// 系统界面语言。
    /// </param>
    /// <returns>
    /// 应用语言代码。
    /// </returns>
    private static string PreferCulture(string osUiCulture)
    {
        var name = osUiCulture.Replace('_', '-');
        if (name.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Hant", StringComparison.OrdinalIgnoreCase))
            return "zh-HK";
        if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            return "zh-CN";
        if (name.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
            return "ja-JP";
        if (name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            return "en-US";
        return DefaultCulture;
    }

    /// <summary>
    /// 语言配置完整路径。
    /// </summary>
    /// <returns>
    /// 运行目录下的 TaktCulture.xml。
    /// </returns>
    private static string PersistPath
        => Path.Combine(AppContext.BaseDirectory, PersistFileName);

    /// <summary>
    /// 把当前语言写入 TaktCulture.xml。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    private static void TrySavePersisted(string cultureCode)
    {
        try
        {
            var doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            var root = doc.CreateElement("Root");
            doc.AppendChild(root);
            var node = doc.CreateElement("Culture");
            node.SetAttribute("Code", cultureCode);
            node.SetAttribute("UserChosen", "1");
            root.AppendChild(node);
            doc.Save(PersistPath);
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "保存语言失败 Path={Path}", PersistPath);
        }
    }

    /// <summary>
    /// 通用实体仓储。
    /// </summary>
    private readonly ITaktRepository<TaktSerialTxtCulture> _serialTxtCultureRepository;

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public Task<TaktPagedResult<TaktSerialTxtCultureDto>> GetSerialTxtCultureListAsync(TaktSerialTxtCultureQueryDto? query)
        => Task.Run(() =>
        {
            List<TaktSerialTxtCulture> snapshot;
            lock (_gate)
                snapshot = [.. _cultures];
            query ??= new TaktSerialTxtCultureQueryDto();
            var predicate = QueryExpression(query).Compile();
            var rows = snapshot.Where(predicate).ToList();
            var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
            var pageSize = query.PageSize;
            var data = pageSize <= 0 ? rows : rows.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new TaktPagedResult<TaktSerialTxtCultureDto>
            {
                Items = data.Adapt<List<TaktSerialTxtCultureDto>>(),
                PageIndex = pageSize <= 0 ? 1 : pageIndex,
                PageSize = pageSize <= 0 ? data.Count : pageSize,
                TotalCount = rows.Count
            };
        });

    /// <summary>
    /// 按主键读取。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public Task<TaktSerialTxtCultureDto?> GetSerialTxtCultureByIdAsync(long id)
        => Task.Run(() =>
        {
            lock (_gate)
            {
                var row = _cultures.FirstOrDefault(x => x.Id == id);
                if (row is not null)
                    return row.Adapt<TaktSerialTxtCultureDto>();
            }
            return (_serialTxtCultureRepository.GetByIdAsync(id).GetAwaiter().GetResult())?.Adapt<TaktSerialTxtCultureDto>();
        });

    /// <summary>
    /// 新增。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public Task<TaktSerialTxtCultureDto> CreateSerialTxtCultureAsync(TaktSerialTxtCultureCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var culture = new TaktSerialTxtCultureDto();
            var keptId = culture.Id;
            dto.Adapt(culture);
            culture.Id = keptId;
            SaveCulture(culture);
            return GetByCode(culture.CultureCode) ?? throw new InvalidOperationException("ui.text.culturedoesnotexist2.message");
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
    public Task<TaktSerialTxtCultureDto> UpdateSerialTxtCultureAsync(TaktSerialTxtCultureUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var culture = new TaktSerialTxtCultureDto();
            dto.Adapt(culture);
            SaveCulture(culture);
            return GetByCode(culture.CultureCode) ?? throw new InvalidOperationException("ui.text.culturedoesnotexist2.message");
        });

    /// <summary>
    /// 删除。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public Task DeleteSerialTxtCultureAsync(long id)
        => Task.Run(() =>
        {
            var row = (_serialTxtCultureRepository.GetByIdAsync(id).GetAwaiter().GetResult())?.Adapt<TaktSerialTxtCultureDto>() ?? throw new InvalidOperationException("ui.text.culturedoesnotexist2.message");
            DeleteCulture(row.CultureCode);
        });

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
    public Task<(string fileName, byte[] content)> GetSerialTxtCultureTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtCultureImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtCultureAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtCultureImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row =>
            {
                var culture = new TaktSerialTxtCultureDto();
                var keptId = culture.Id;
            row.Adapt(culture);
            culture.Id = keptId;
                SaveCulture(culture);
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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtCultureAsync(TaktSerialTxtCultureQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _serialTxtCultureRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSerialTxtCultureExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktSerialTxtCulture, bool>> QueryExpression(TaktSerialTxtCultureQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtCultureQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtCulture>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keyword)) ||
                (x.CultureName != null && x.CultureName.Contains(keyword)) ||
                (x.NativeName != null && x.NativeName.Contains(keyword)) ||
                (x.CultureIcon != null && x.CultureIcon.Contains(keyword)) ||
                (x.DateFormat != null && x.DateFormat.Contains(keyword)) ||
                (x.CurrencyCode != null && x.CurrencyCode.Contains(keyword)) ||
                (x.Calendar != null && x.Calendar.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.CultureCode))
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(queryDto.CultureCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CultureName))
            exp = exp.And(x => x.CultureName != null && x.CultureName.Contains(queryDto.CultureName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.NativeName))
            exp = exp.And(x => x.NativeName != null && x.NativeName.Contains(queryDto.NativeName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CultureIcon))
            exp = exp.And(x => x.CultureIcon != null && x.CultureIcon.Contains(queryDto.CultureIcon.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.DateFormat))
            exp = exp.And(x => x.DateFormat != null && x.DateFormat.Contains(queryDto.DateFormat.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(queryDto.CurrencyCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Calendar))
            exp = exp.And(x => x.Calendar != null && x.Calendar.Contains(queryDto.Calendar.Trim()));

        if (queryDto.IsDefault is not null)
            exp = exp.And(x => x.IsDefault == queryDto.IsDefault.Value);

        if (queryDto.IsBuiltin is not null)
            exp = exp.And(x => x.IsBuiltin == queryDto.IsBuiltin.Value);

        if (queryDto.IsEnabled is not null)
            exp = exp.And(x => x.IsEnabled == queryDto.IsEnabled.Value);

        if (queryDto.SortOrder is not null)
            exp = exp.And(x => x.SortOrder == queryDto.SortOrder.Value);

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
