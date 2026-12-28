// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtLanguageService.cs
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
/// 未手动切换时，按本机信息 OsUiLanguage（CultureInfo.InstalledUICulture）选定默认语言。
/// 用户切换后的语言写入运行目录 TaktLanguage.xml。
/// 加载失败时本次会话保持已选定语言，没有则按系统界面语言选定。
/// 语言种子由与 InitDb 平级的 Seed 写入。
/// </remarks>
public sealed class TaktSerialTxtLanguageService : ITaktSerialTxtLanguageService
{
    /// <summary>
    /// 系统语言无法对应时的回退语言代码。
    /// </summary>
    /// <remarks>
    /// en-US。
    /// </remarks>
    internal const string DefaultLanguage = "en-US";

    /// <summary>
    /// 翻译文案回退语言。
    /// </summary>
    /// <remarks>
    /// 翻译种子界面文案目前写入 zh-CN。
    /// </remarks>
    internal const string FallbackTextLanguage = "zh-CN";

    /// <summary>
    /// 语言配置文件名。
    /// </summary>
    internal const string PersistFileName = "TaktLanguage.xml";

    private readonly object _gate = new();
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private List<TaktSerialTxtLanguage> _languages = [];
    private string _currentUser = string.Empty;
    private string? _osUiLanguage;
    /// <summary>
    /// 登录前是否已装入种子或数据库语言信息。
    /// </summary>
    private bool _localCatalogPrepared;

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
    /// 当前语言在 PrepareLocalCatalog 中按用户选择或系统界面语言选定。
    /// </remarks>
    public TaktSerialTxtLanguageService(ITaktRepository<TaktSerialTxtLanguage> repository, TaktDbOptions dbOptions, ITaktDbContext dbContext)
    {
        _serialTxtLanguageRepository = repository ?? throw new ArgumentNullException(nameof(repository));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        PrepareLocalCatalog(CultureInfo.InstalledUICulture.Name);
    }

    /// <summary>
    /// 当前语言代码。
    /// </summary>
    public string CurrentLanguage { get; private set; } = DefaultLanguage;

    /// <summary>
    /// 当前语言变更。
    /// </summary>
    public event EventHandler? LanguageChanged;

    /// <summary>
    /// 登录前加载内置语言信息，并按用户已选语言或系统界面语言选定当前语言。
    /// </summary>
    /// <remarks>
    /// 仅在语言信息尚未从数据库加载时使用种子 en-US / ja-JP / zh-CN / zh-HK。
    /// osUiLanguage 来自本机信息 OsUiLanguage，对应 CultureInfo.InstalledUICulture。
    /// 登录页选定的语言在随后 EnsureAndLoad 中保留。
    /// </remarks>
    /// <param name="osUiLanguage">
    /// 操作系统界面语言。
    /// </param>
    public void PrepareLocalCatalog(string? osUiLanguage)
    {
        _osUiLanguage = osUiLanguage;
        lock (_gate)
        {
            if (_localCatalogPrepared)
                return;

            _languages = TaktLanguageSeed.Rows().ToList();
            CurrentLanguage = ResolveCurrent(_languages);
            _localCatalogPrepared = true;
        }

        ApplyUiCulture(CurrentLanguage);
    }

    /// <summary>
    /// 建表、加载语言信息；已选定且仍是否启用的语言保留，否则按用户已选语言或系统界面语言选定。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="osUiLanguage">
    /// 操作系统界面语言。
    /// </param>
    public void EnsureAndLoad(string userName, string? osUiLanguage)
    {
        _osUiLanguage = osUiLanguage;
        _currentUser = userName.Trim();
        try
        {
            var db = _dbContext;
            db.EnsureLogTables();
            var rows = _serialTxtLanguageRepository.GetListAsync(x => x.IsDeleted == 0, x => x.SortOrder, false).GetAwaiter().GetResult();
            var previous = CurrentLanguage;
            lock (_gate)
            {
                var keepPrevious = _localCatalogPrepared;
                _languages = rows;
                var enabledPrevious = rows.FirstOrDefault(x =>
                    x.IsEnabled != 0
                    && string.Equals(x.LanguageCode, previous, StringComparison.OrdinalIgnoreCase));
                CurrentLanguage = keepPrevious && enabledPrevious is not null
                    ? enabledPrevious.LanguageCode
                    : ResolveCurrent(rows);
                _localCatalogPrepared = true;
            }

            ApplyUiCulture(CurrentLanguage);
            if (!string.Equals(previous, CurrentLanguage, StringComparison.OrdinalIgnoreCase))
                LanguageChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "语言表加载失败，本次会话保持当前语言");
            lock (_gate)
            {
                if (!_localCatalogPrepared)
                {
                    _languages = TaktLanguageSeed.Rows().ToList();
                    CurrentLanguage = ResolveCurrent(_languages);
                    _localCatalogPrepared = true;
                }
            }

            ApplyUiCulture(CurrentLanguage);
        }
    }

    /// <summary>
    /// 是否启用中的语言信息。
    /// </summary>
    /// <returns>
    /// 已是否启用语言。
    /// </returns>
    private IReadOnlyList<TaktSerialTxtLanguageDto> ListLanguages()
    {
        lock (_gate)
            return _languages.Where(x => x.IsEnabled != 0).Adapt<List<TaktSerialTxtLanguageDto>>();
    }

    /// <summary>
    /// 未删除的全部语言信息，含停用项。
    /// </summary>
    /// <returns>
    /// 语言行。
    /// </returns>
    private IReadOnlyList<TaktSerialTxtLanguageDto> ListAllLanguages()
    {
        lock (_gate)
            return _languages.Adapt<List<TaktSerialTxtLanguageDto>>();
    }

    /// <summary>
    /// 按语言代码取语言信息行。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 匹配行；没有则为 null。
    /// </returns>
    private TaktSerialTxtLanguageDto? GetByCode(string languageCode)
    {
        var code = languageCode.Trim();
        lock (_gate)
        {
            var row = _languages.FirstOrDefault(x =>
                string.Equals(x.LanguageCode, code, StringComparison.OrdinalIgnoreCase));
            return row is null ? null : row.Adapt<TaktSerialTxtLanguageDto>();
        }
    }

    /// <summary>
    /// 切换当前语言。代码必须是已是否启用语言。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    public void SetCurrentLanguage(string languageCode)
    {
        var row = GetByCode(languageCode);
        if (row is null || row.IsEnabled == 0)
            throw new InvalidOperationException("ui.text.languagenotavailable.message" + languageCode);
        var changed = !string.Equals(CurrentLanguage, row.LanguageCode, StringComparison.OrdinalIgnoreCase);
        CurrentLanguage = row.LanguageCode;
        ApplyUiCulture(CurrentLanguage);
        TrySavePersisted(CurrentLanguage);
        if (changed)
            LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// 写入或更新一条语言。
    /// </summary>
    /// <param name="language">
    /// 语言行。
    /// </param>
    private void SaveLanguage(TaktSerialTxtLanguageDto language)
    {
        var code = language.LanguageCode.Trim();
        var name = language.LanguageName.Trim();
        if (code.Length == 0 || name.Length == 0)
            throw new InvalidOperationException("ui.text.languagecodeandnamecannotbeempty.required");
        if (!TaktRegexHelper.IsLanguageCode(code))
            throw new InvalidOperationException("ui.text.languagecode.invalid");
        if (!TaktRegexHelper.IsLanguageName(name))
            throw new InvalidOperationException("ui.text.languagename.invalid");

        if (language.IsEnabled == 0)
            EnsureEnabledRemaining(code);

        var db = _dbContext;
        db.EnsureLogTables();
        var existing = _serialTxtLanguageRepository.GetListAsync(x => x.LanguageCode == code, true).GetAwaiter().GetResult().FirstOrDefault();
        var currentMax = _serialTxtLanguageRepository.GetMaxIntAsync(x => true, x => x.SortOrder, true).GetAwaiter().GetResult();
        if (existing is null)
        {
            _serialTxtLanguageRepository.CreateAsync(new TaktSerialTxtLanguage
            {
                LanguageCode = code,
                LanguageName = name,
                NativeName = language.NativeName,
                LanguageIcon = language.LanguageIcon,
                IsDefault = language.IsDefault,
                IsBuiltin = language.IsBuiltin,
                IsEnabled = language.IsEnabled,
                SortOrder = TaktSortOrder.Next(currentMax),
                ExtField = language.ExtField,
                Remark = language.Remark,
                CreatedBy = TaktActor.Stamp(_currentUser)
            }).GetAwaiter().GetResult();
        }
        else
        {
            existing.LanguageName = name;
            existing.NativeName = language.NativeName;
            existing.LanguageIcon = language.LanguageIcon;
            existing.IsDefault = language.IsDefault;
            existing.IsEnabled = language.IsEnabled;
            existing.IsDeleted = 0;
            existing.DeletedBy = null;
            existing.DeletedAt = null;
            existing.SortOrder = TaktSortOrder.KeepOrNext(existing.SortOrder, currentMax);
            existing.ApplyBaseFields(language.ExtField, language.Remark);
            existing.UpdatedBy = TaktActor.Stamp(_currentUser);
            existing.UpdatedAt = DateTime.Now;
            _serialTxtLanguageRepository.UpdateAsync(existing).GetAwaiter().GetResult();
        }

        if (language.IsDefault != 0)
            ClearOtherDefaults(code);

        EnsureAndLoad(_currentUser, CurrentLanguage);
    }

    /// <summary>
    /// 软删除一条语言。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <remarks>
    /// 内置语言不能删除。删除当前语言后回退到仍启用的语言。
    /// </remarks>
    private void DeleteLanguage(string languageCode)
    {
        var code = languageCode.Trim();
        if (code.Length == 0)
            throw new InvalidOperationException("ui.text.text37b3c34d.required");

        var db = _dbContext;
        db.EnsureLogTables();
        var existing = _serialTxtLanguageRepository.FirstAsync(x => x.IsDeleted == 0 && x.LanguageCode == code).GetAwaiter().GetResult()
            ?? throw new InvalidOperationException("ui.text.text158156b0.message" + code);
        if (existing.IsBuiltin != 0)
            throw new InvalidOperationException("ui.text.text6bd1cf9c.message");
        EnsureEnabledRemaining(code);

        existing.IsDeleted = 1;
        existing.DeletedBy = TaktActor.Stamp(_currentUser);
        existing.DeletedAt = DateTime.Now;
        existing.UpdatedBy = existing.DeletedBy;
        existing.UpdatedAt = existing.DeletedAt;
        _serialTxtLanguageRepository.UpdateAsync(existing).GetAwaiter().GetResult();
        EnsureAndLoad(_currentUser, CurrentLanguage);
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
            if (_languages.Any(x =>
                    x.IsEnabled != 0
                    && !string.Equals(x.LanguageCode, exceptCode, StringComparison.OrdinalIgnoreCase)))
                return;
        }

        throw new InvalidOperationException("ui.text.text2a949c73.message");
    }

    /// <summary>
    /// 取消其他语言的默认标记。
    /// </summary>
    /// <param name="keepCode">
    /// 保留默认的语言代码。
    /// </param>
    private void ClearOtherDefaults(string keepCode)
    {
        var others = _serialTxtLanguageRepository.GetListAsync(x => x.IsDeleted == 0 && x.IsDefault != 0 && x.LanguageCode != keepCode).GetAwaiter().GetResult();
        foreach (var row in others)
        {
            row.IsDefault = 0;
            row.UpdatedBy = TaktActor.Stamp(_currentUser);
            row.UpdatedAt = DateTime.Now;
        }

        if (others.Count > 0)
            _serialTxtLanguageRepository.UpdateRangeAsync(others).GetAwaiter().GetResult();
    }

    /// <summary>
    /// 按用户已选语言、系统界面语言与是否启用语言信息选定当前语言。
    /// </summary>
    /// <param name="rows">
    /// 语言信息。
    /// </param>
    /// <returns>
    /// 当前语言代码。
    /// </returns>
    private string ResolveCurrent(IReadOnlyList<TaktSerialTxtLanguage> rows)
    {
        var enabled = rows.Where(x => x.IsEnabled != 0).ToList();
        var persisted = TryLoadPersisted();
        if (!TaktStringHelper.IsNullOrWhiteSpace(persisted))
        {
            var persistedRow = enabled.FirstOrDefault(x =>
                string.Equals(x.LanguageCode, persisted, StringComparison.OrdinalIgnoreCase));
            if (persistedRow is not null)
                return persistedRow.LanguageCode;
        }

        return MapOsLanguage(enabled);
    }

    /// <summary>
    /// 把当前语言同步到线程界面区域。
    /// </summary>
    /// <param name="languageCode">
    /// 应用语言代码。
    /// </param>
    /// <remarks>
    /// 界面文案以 CurrentLanguage 为准。进程 CurrentUICulture 可能仍是 en-US，需同步后系统控件才与当前语言一致。
    /// </remarks>
    private static void ApplyUiCulture(string languageCode)
    {
        try
        {
            var culture = CultureInfo.GetCultureInfo(languageCode);
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
        catch (CultureNotFoundException ex)
        {
            Log.Debug(ex, "同步界面区域失败 Language={Language}", languageCode);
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
    private string MapOsLanguage(IReadOnlyList<TaktSerialTxtLanguage> enabled)
    {
        var os = TaktStringHelper.IsNullOrWhiteSpace(_osUiLanguage)
            ? CultureInfo.InstalledUICulture.Name
            : _osUiLanguage.Trim();
        var exact = enabled.FirstOrDefault(x =>
            string.Equals(x.LanguageCode, os, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
            return exact.LanguageCode;

        var preferred = PreferLanguage(os);
        var mapped = enabled.FirstOrDefault(x =>
            string.Equals(x.LanguageCode, preferred, StringComparison.OrdinalIgnoreCase));
        if (mapped is not null)
            return mapped.LanguageCode;

        var fallback = enabled.FirstOrDefault(x =>
            string.Equals(x.LanguageCode, DefaultLanguage, StringComparison.OrdinalIgnoreCase))
            ?? enabled.FirstOrDefault();
        return fallback?.LanguageCode ?? DefaultLanguage;
    }

    /// <summary>
    /// 把系统区域名称归到应用支持的语言代码。
    /// </summary>
    /// <param name="osUiLanguage">
    /// 系统界面语言。
    /// </param>
    /// <returns>
    /// 应用语言代码。
    /// </returns>
    private static string PreferLanguage(string osUiLanguage)
    {
        var name = osUiLanguage.Replace('_', '-');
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
        return DefaultLanguage;
    }

    /// <summary>
    /// 语言配置完整路径。
    /// </summary>
    /// <returns>
    /// 运行目录下的 TaktLanguage.xml。
    /// </returns>
    private static string PersistPath
        => Path.Combine(AppContext.BaseDirectory, PersistFileName);

    /// <summary>
    /// 读取用户手动选定的语言代码。
    /// </summary>
    /// <returns>
    /// 语言代码；文件不存在、未标记用户选择或无效时为 null。
    /// </returns>
    private static string? TryLoadPersisted()
    {
        var path = PersistPath;
        if (!File.Exists(path))
            return null;

        try
        {
            var doc = TaktConfigGuard.LoadXml(path);
            var chosen = doc.SelectSingleNode("/Root/Language/@UserChosen")?.Value?.Trim();
            if (!string.Equals(chosen, "1", StringComparison.Ordinal))
                return null;
            var value = doc.SelectSingleNode("/Root/Language/@Code")?.Value?.Trim();
            return TaktStringHelper.IsNullOrWhiteSpace(value) ? null : value;
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "读取语言失败 Path={Path}", path);
            return null;
        }
    }

    /// <summary>
    /// 把当前语言写入 TaktLanguage.xml。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    private static void TrySavePersisted(string languageCode)
    {
        try
        {
            var doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            var root = doc.CreateElement("Root");
            doc.AppendChild(root);
            var node = doc.CreateElement("Language");
            node.SetAttribute("Code", languageCode);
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
    private readonly ITaktRepository<TaktSerialTxtLanguage> _serialTxtLanguageRepository;

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public Task<TaktPagedResult<TaktSerialTxtLanguageDto>> GetSerialTxtLanguageListAsync(TaktSerialTxtLanguageQueryDto? query)
        => Task.Run(() =>
        {
            List<TaktSerialTxtLanguage> snapshot;
            lock (_gate)
                snapshot = [.. _languages];
            query ??= new TaktSerialTxtLanguageQueryDto();
            var predicate = QueryExpression(query).Compile();
            var rows = snapshot.Where(predicate).ToList();
            var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
            var pageSize = query.PageSize;
            var data = pageSize <= 0 ? rows : rows.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new TaktPagedResult<TaktSerialTxtLanguageDto>
            {
                Items = data.Adapt<List<TaktSerialTxtLanguageDto>>(),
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
    public Task<TaktSerialTxtLanguageDto?> GetSerialTxtLanguageByIdAsync(long id)
        => Task.Run(() =>
        {
            lock (_gate)
            {
                var row = _languages.FirstOrDefault(x => x.Id == id);
                if (row is not null)
                    return row.Adapt<TaktSerialTxtLanguageDto>();
            }
            return (_serialTxtLanguageRepository.GetByIdAsync(id).GetAwaiter().GetResult())?.Adapt<TaktSerialTxtLanguageDto>();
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
    public Task<TaktSerialTxtLanguageDto> CreateSerialTxtLanguageAsync(TaktSerialTxtLanguageCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var language = new TaktSerialTxtLanguageDto();
            var keptId = language.Id;
            dto.Adapt(language);
            language.Id = keptId;
            SaveLanguage(language);
            return GetByCode(language.LanguageCode) ?? throw new InvalidOperationException("ui.text.text1b082ed8.message");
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
    public Task<TaktSerialTxtLanguageDto> UpdateSerialTxtLanguageAsync(TaktSerialTxtLanguageUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var language = new TaktSerialTxtLanguageDto();
            dto.Adapt(language);
            SaveLanguage(language);
            return GetByCode(language.LanguageCode) ?? throw new InvalidOperationException("ui.text.text1b082ed8.message");
        });

    /// <summary>
    /// 删除。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public Task DeleteSerialTxtLanguageAsync(long id)
        => Task.Run(() =>
        {
            var row = (_serialTxtLanguageRepository.GetByIdAsync(id).GetAwaiter().GetResult())?.Adapt<TaktSerialTxtLanguageDto>() ?? throw new InvalidOperationException("ui.text.text1b082ed8.message");
            DeleteLanguage(row.LanguageCode);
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
    public Task<(string fileName, byte[] content)> GetSerialTxtLanguageTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtLanguageImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtLanguageAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtLanguageImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row =>
            {
                var language = new TaktSerialTxtLanguageDto();
                var keptId = language.Id;
            row.Adapt(language);
            language.Id = keptId;
                SaveLanguage(language);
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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtLanguageAsync(TaktSerialTxtLanguageQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _serialTxtLanguageRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSerialTxtLanguageExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktSerialTxtLanguage, bool>> QueryExpression(TaktSerialTxtLanguageQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtLanguageQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtLanguage>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.LanguageCode != null && x.LanguageCode.Contains(keyword)) ||
                (x.LanguageName != null && x.LanguageName.Contains(keyword)) ||
                (x.NativeName != null && x.NativeName.Contains(keyword)) ||
                (x.LanguageIcon != null && x.LanguageIcon.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.LanguageCode))
            exp = exp.And(x => x.LanguageCode != null && x.LanguageCode.Contains(queryDto.LanguageCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.LanguageName))
            exp = exp.And(x => x.LanguageName != null && x.LanguageName.Contains(queryDto.LanguageName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.NativeName))
            exp = exp.And(x => x.NativeName != null && x.NativeName.Contains(queryDto.NativeName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.LanguageIcon))
            exp = exp.And(x => x.LanguageIcon != null && x.LanguageIcon.Contains(queryDto.LanguageIcon.Trim()));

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
