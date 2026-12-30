// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtTranslationService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译表加载、取值与维护。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using Serilog;
using SqlSugar;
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
/// 翻译服务。
/// </summary>
/// <remarks>
/// 加载失败时回退调用方原文。
/// 翻译种子由与 InitDb 平级的 Seed 写入。
/// </remarks>
public sealed class TaktSerialTxtTranslationService : ITaktSerialTxtTranslationService
{
    private readonly ITaktSerialTxtCultureService _culture;
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private readonly object _gate = new();
    private List<TaktSerialTxtTranslation> _rows = [];
    private Dictionary<string, string> _map = new(StringComparer.OrdinalIgnoreCase);
    private bool _databaseLoaded;
    private string _currentUser = string.Empty;

    /// <summary>
    /// 构造翻译服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="culture">
    /// 语言服务。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置，含 Database:DbType。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    public TaktSerialTxtTranslationService(ITaktRepository<TaktSerialTxtTranslation> repository, ITaktSerialTxtCultureService culture, TaktDbOptions dbOptions, ITaktDbContext dbContext)
    {
        _serialTxtTranslationRepository = repository ?? throw new ArgumentNullException(nameof(repository));
        _culture = culture ?? throw new ArgumentNullException(nameof(culture));
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        PrepareLocalCatalog();
    }

    /// <summary>
    /// 登录前装入翻译种子缓存。
    /// </summary>
    /// <remarks>
    /// 数据库尚未加载时使用 TaktTranslationSeed。
    /// 目录已经装入时直接返回，避免登录再次覆盖数据库译文。
    /// </remarks>
    public void PrepareLocalCatalog()
    {
        lock (_gate)
        {
            if (_rows.Count > 0 && _map.Count > 0)
                return;
        }

        var rows = TaktTranslationSeed.Rows().ToList();
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
            map[row.CultureCode + "\n" + row.TransKey] = row.TransValue;
        lock (_gate)
        {
            _rows = rows;
            _map = map;
        }
    }

    /// <summary>
    /// 翻译表是否已在登录后装入。
    /// </summary>
    /// <remarks>
    /// EnsureAndLoad 成功进入后为 true。登录前为 false，界面读取登录前资源文件。
    /// </remarks>
    public bool IsDatabaseLoaded => _databaseLoaded;

    /// <summary>
    /// 建表并加载翻译缓存。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    public void EnsureAndLoad(string userName)
    {
        _databaseLoaded = true;
        _currentUser = userName.Trim();
        try
        {
            var db = _dbContext;
            db.EnsureLogTables();
            var rows = _serialTxtTranslationRepository.GetListAsync(x => x.IsDeleted == 0, x => x.SortOrder, false).GetAwaiter().GetResult();
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var merged = new List<TaktSerialTxtTranslation>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var seedRows = TaktTranslationSeed.Rows();
            var zhSeed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var seed in seedRows)
            {
                map[seed.CultureCode + "\n" + seed.TransKey] = seed.TransValue;
                if (string.Equals(seed.CultureCode, TaktSerialTxtCultureService.SourceTextCulture, StringComparison.OrdinalIgnoreCase))
                    zhSeed[seed.TransKey] = seed.TransValue;
            }

            foreach (var row in rows)
            {
                var key = row.CultureCode + "\n" + row.TransKey;
                if (ShouldUseDatabaseValue(row, zhSeed))
                    map[key] = row.TransValue;
                if (seen.Add(key))
                    merged.Add(row);
            }

            foreach (var seed in seedRows)
            {
                var key = seed.CultureCode + "\n" + seed.TransKey;
                if (seen.Add(key))
                    merged.Add(seed);
            }

            lock (_gate)
            {
                _rows = merged;
                _map = map;
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "翻译表加载失败，本次会话回退种子文案");
            PrepareLocalCatalog();
        }
    }

    /// <summary>
    /// 按已选定语言直接取译文。该语言没有而英文有时退回英文，全部没有则退回翻译键。
    /// </summary>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="fallback">
    /// 缺省原文。
    /// </param>
    /// <returns>
    /// 翻译值或 fallback。
    /// </returns>
    public string GetText(string transKey, string fallback)
        => GetText(_culture.CurrentCulture, transKey, fallback);

    /// <summary>
    /// 按指定语言取文案。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="fallback">
    /// 缺省原文。
    /// </param>
    /// <returns>
    /// 翻译值或 fallback。
    /// </returns>
    /// <remarks>
    /// 先取指定语言的库值与种子。该语言没有而英文有时退回英文，全部没有则退回翻译键。
    /// </remarks>
    public string GetText(string cultureCode, string transKey, string fallback)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(transKey))
            return fallback;
        transKey = transKey.Trim();
        var code = TaktStringHelper.IsNullOrWhiteSpace(cultureCode)
            ? _culture.CurrentCulture
            : cultureCode.Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(code))
            code = TaktSerialTxtCultureService.DefaultCulture;

        if (TryGetCultureText(code, transKey, out var current))
            return current;

        var seed = TaktTranslationSeed.Text(code, transKey);
        if (IsResolvedTranslation(seed, transKey))
            return seed;

        if (!string.Equals(code, TaktSerialTxtCultureService.DefaultCulture, StringComparison.OrdinalIgnoreCase))
        {
            if (TryGetCultureText(TaktSerialTxtCultureService.DefaultCulture, transKey, out var english))
                return english;
            var englishSeed = TaktTranslationSeed.Text(TaktSerialTxtCultureService.DefaultCulture, transKey);
            if (IsResolvedTranslation(englishSeed, transKey))
                return englishSeed;
        }

        return transKey;
    }

    /// <summary>
    /// 按语言代码取已装入的译文。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="value">
    /// 命中的译文。
    /// </param>
    /// <returns>
    /// 该语言存在可用译文时为 true。
    /// </returns>
    private bool TryGetCultureText(string cultureCode, string transKey, out string value)
    {
        lock (_gate)
        {
            if (_map.TryGetValue(cultureCode + "\n" + transKey, out var found)
                && IsResolvedTranslation(found, transKey))
            {
                value = found;
                return true;
            }
        }

        value = string.Empty;
        return false;
    }

    /// <summary>
    /// 翻译列表。cultureCode 为空时返回全部。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码；空则返回全部。
    /// </param>
    /// <returns>
    /// 翻译行。
    /// </returns>
    private IReadOnlyList<TaktSerialTxtTranslationDto> ListTranslations(string? cultureCode)
    {
        lock (_gate)
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(cultureCode))
                return _rows.Adapt<List<TaktSerialTxtTranslationDto>>();
            var code = cultureCode.Trim();
            return _rows.Where(x => string.Equals(x.CultureCode, code, StringComparison.OrdinalIgnoreCase)).Adapt<List<TaktSerialTxtTranslationDto>>();
        }
    }

    /// <summary>
    /// 写入或更新一条翻译。
    /// </summary>
    /// <param name="translation">
    /// 翻译行。
    /// </param>
    private void SaveTranslation(TaktSerialTxtTranslationDto translation)
    {
        var code = translation.CultureCode.Trim();
        var key = translation.TransKey.Trim();
        if (code.Length == 0 || key.Length == 0)
            throw new InvalidOperationException("ui.text.culturecodeandtranslationkeycannotbeempty.required");
        if (!TaktRegexHelper.IsCultureCode(code))
            throw new InvalidOperationException("ui.text.culturecode.invalid");
        if (!TaktTransKey.IsValid(key))
            throw new InvalidOperationException("ui.text.translationkeymustbelowercaseenglishwith.message");
        if (!TaktRegexHelper.IsTransValue(translation.TransValue))
            throw new InvalidOperationException("ui.text.transvalue.invalid");

        var db = _dbContext;
        db.EnsureLogTables();
        var existing = _serialTxtTranslationRepository.GetListAsync(x => x.CultureCode == code && x.TransKey == key, true).GetAwaiter().GetResult().FirstOrDefault();
        var currentMax = _serialTxtTranslationRepository.GetMaxIntAsync(x => true, x => x.SortOrder, true).GetAwaiter().GetResult();
        if (existing is null)
        {
            _serialTxtTranslationRepository.CreateAsync(new TaktSerialTxtTranslation
            {
                CultureCode = code,
                TransKey = key,
                TransValue = translation.TransValue ?? string.Empty,
                Module = TaktStringHelper.IsNullOrWhiteSpace(translation.Module) ? "Frontend" : translation.Module.Trim(),
                Description = translation.Description,
                SortOrder = TaktSortOrder.Next(currentMax),
                ExtField = translation.ExtField,
                Remark = translation.Remark,
                CreatedBy = TaktActor.Stamp(_currentUser)
            }).GetAwaiter().GetResult();
        }
        else
        {
            existing.TransValue = translation.TransValue ?? string.Empty;
            existing.Module = TaktStringHelper.IsNullOrWhiteSpace(translation.Module) ? existing.Module : translation.Module.Trim();
            existing.Description = translation.Description;
            existing.IsDeleted = 0;
            existing.DeletedBy = null;
            existing.DeletedAt = null;
            existing.SortOrder = TaktSortOrder.KeepOrNext(existing.SortOrder, currentMax);
            existing.ApplyBaseFields(translation.ExtField, translation.Remark);
            existing.UpdatedBy = TaktActor.Stamp(_currentUser);
            existing.UpdatedAt = DateTime.Now;
            _serialTxtTranslationRepository.UpdateAsync(existing).GetAwaiter().GetResult();
        }

        EnsureAndLoad(_currentUser);
    }

    /// <summary>
    /// 未删除的全部翻译行。
    /// </summary>
    /// <returns>
    /// 翻译行。
    /// </returns>
    private IReadOnlyList<TaktSerialTxtTranslationDto> ListAllTranslations()
    {
        if (!_databaseLoaded)
            return ListTranslations(null);

        var db = _dbContext;
        db.EnsureLogTables();
        return _serialTxtTranslationRepository.GetListAsync(x => x.IsDeleted == 0, x => x.SortOrder, false).GetAwaiter().GetResult()
            .Select(item => item.Adapt<TaktSerialTxtTranslationDto>())
            .ToList();
    }

    /// <summary>
    /// 软删除一条翻译。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    private void DeleteTranslation(string cultureCode, string transKey)
    {
        var code = cultureCode.Trim();
        var key = transKey.Trim();
        if (code.Length == 0 || key.Length == 0)
            throw new InvalidOperationException("ui.text.culturecodeandtranslationkeycannotbeempty.required");
        if (!TaktRegexHelper.IsCultureCode(code))
            throw new InvalidOperationException("ui.text.culturecode.invalid");

        var db = _dbContext;
        db.EnsureLogTables();
        var existing = _serialTxtTranslationRepository.FirstAsync(x => x.IsDeleted == 0 && x.CultureCode == code && x.TransKey == key).GetAwaiter().GetResult()
            ?? throw new InvalidOperationException("ui.text.translationdoesnotexist.message" + code + " / " + key);

        existing.IsDeleted = 1;
        existing.DeletedBy = TaktActor.Stamp(_currentUser);
        existing.DeletedAt = DateTime.Now;
        existing.UpdatedBy = existing.DeletedBy;
        existing.UpdatedAt = existing.DeletedAt;
        _serialTxtTranslationRepository.UpdateAsync(existing).GetAwaiter().GetResult();
        EnsureAndLoad(_currentUser);
    }

    /// <summary>
    /// 判断数据库译文是否应覆盖种子。
    /// </summary>
    /// <param name="row">
    /// 数据库翻译行。
    /// </param>
    /// <param name="zhSeed">
    /// 简体种子原文。
    /// </param>
    /// <returns>
    /// 用户改过的译文返回 true。
    /// </returns>
    /// <remarks>
    /// 库值仍等于翻译键、仍含 ui.text. 或仍等于简体原文时保留种子译文。
    /// </remarks>
    private static bool ShouldUseDatabaseValue(
        TaktSerialTxtTranslation row,
        Dictionary<string, string> zhSeed)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(row.TransValue))
            return false;
        if (string.Equals(row.TransValue, row.TransKey, StringComparison.Ordinal)
            || row.TransValue.Contains("ui.text.", StringComparison.Ordinal))
            return false;
        if (string.Equals(row.CultureCode, TaktSerialTxtCultureService.SourceTextCulture, StringComparison.OrdinalIgnoreCase))
            return true;
        if (zhSeed.TryGetValue(row.TransKey, out var zh) && string.Equals(row.TransValue, zh, StringComparison.Ordinal))
            return false;
        if (IsForbiddenEnglishMix(row.CultureCode, row.TransValue))
            return false;
        return true;
    }

    /// <summary>
    /// 判断英文界面是否夹了中文或日文。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="value">
    /// 待检查译文。
    /// </param>
    /// <returns>
    /// 英文界面含汉字或假名时为 true。
    /// </returns>
    /// <remarks>
    /// 默认语言是 en-US。中文、日文界面允许夹英文。
    /// </remarks>
    private static bool IsForbiddenEnglishMix(string cultureCode, string? value)
    {
        if (!string.Equals(cultureCode, TaktSerialTxtCultureService.DefaultCulture, StringComparison.OrdinalIgnoreCase)
            || TaktStringHelper.IsNullOrWhiteSpace(value))
            return false;

        foreach (var ch in value)
        {
            if (ch >= 0x3040 && ch <= 0x30FF || ch >= 0x4E00 && ch <= 0x9FFF)
                return true;
        }

        return false;
    }

    /// <summary>
    /// 判断译文是否已经离开翻译键。
    /// </summary>
    /// <param name="value">
    /// 待检查译文。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 非空、不等于翻译键且不含 ui.text. 时为 true。
    /// </returns>
    private static bool IsResolvedTranslation(string? value, string transKey)
        => !TaktStringHelper.IsNullOrWhiteSpace(value)
            && !string.Equals(value, transKey, StringComparison.Ordinal)
            && !value.Contains("ui.text.", StringComparison.Ordinal);

    /// <summary>
    /// 通用实体仓储。
    /// </summary>
    private readonly ITaktRepository<TaktSerialTxtTranslation> _serialTxtTranslationRepository;

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public Task<TaktPagedResult<TaktSerialTxtTranslationDto>> GetSerialTxtTranslationListAsync(TaktSerialTxtTranslationQueryDto? query)
        => Task.Run(() =>
        {
            if (!_databaseLoaded)
            {
                List<TaktSerialTxtTranslation> snapshot;
                lock (_gate)
                    snapshot = [.. _rows];
                query ??= new TaktSerialTxtTranslationQueryDto();
                var predicate = QueryExpression(query).Compile();
                var rows = snapshot.Where(predicate).ToList();
                var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
                var pageSize = query.PageSize;
                var data = pageSize <= 0 ? rows : rows.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new TaktPagedResult<TaktSerialTxtTranslationDto>
                {
                    Items = data.Adapt<List<TaktSerialTxtTranslationDto>>(),
                    PageIndex = pageSize <= 0 ? 1 : pageIndex,
                    PageSize = pageSize <= 0 ? data.Count : pageSize,
                    TotalCount = rows.Count
                };
            }
            query ??= new TaktSerialTxtTranslationQueryDto();
            var dbPredicate = QueryExpression(query);
            var (dbData, dbTotal) = _serialTxtTranslationRepository.GetPagedAsync(query.PageIndex, query.PageSize, dbPredicate).GetAwaiter().GetResult();
            var dbPageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
            var dbPageSize = query.PageSize;
            return new TaktPagedResult<TaktSerialTxtTranslationDto>
            {
                Items = dbData.Adapt<List<TaktSerialTxtTranslationDto>>(),
                PageIndex = dbPageSize <= 0 ? 1 : dbPageIndex,
                PageSize = dbPageSize <= 0 ? dbData.Count : dbPageSize,
                TotalCount = dbTotal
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
    public async Task<TaktSerialTxtTranslationDto?> GetSerialTxtTranslationByIdAsync(long id)
    {
        var entity = await _serialTxtTranslationRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktSerialTxtTranslationDto>();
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
    public Task<TaktSerialTxtTranslationDto> CreateSerialTxtTranslationAsync(TaktSerialTxtTranslationCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var translation = new TaktSerialTxtTranslationDto();
            var keptId = translation.Id;
            dto.Adapt(translation);
            translation.Id = keptId;
            SaveTranslation(translation);
            return FindTranslation(translation.CultureCode, translation.TransKey);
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
    public Task<TaktSerialTxtTranslationDto> UpdateSerialTxtTranslationAsync(TaktSerialTxtTranslationUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            var translation = new TaktSerialTxtTranslationDto();
            dto.Adapt(translation);
            SaveTranslation(translation);
            return FindTranslation(translation.CultureCode, translation.TransKey);
        });

    /// <summary>
    /// 删除。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public Task DeleteSerialTxtTranslationAsync(long id)
        => Task.Run(() =>
        {
            var row = (_serialTxtTranslationRepository.GetByIdAsync(id).GetAwaiter().GetResult())?.Adapt<TaktSerialTxtTranslationDto>() ?? throw new InvalidOperationException("ui.text.translationdoesnotexist2.message");
            DeleteTranslation(row.CultureCode, row.TransKey);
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
    public Task<(string fileName, byte[] content)> GetSerialTxtTranslationTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtTranslationImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtTranslationAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtTranslationImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row =>
            {
                var translation = new TaktSerialTxtTranslationDto();
                var keptId = translation.Id;
            row.Adapt(translation);
            translation.Id = keptId;
                SaveTranslation(translation);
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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtTranslationAsync(TaktSerialTxtTranslationQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _serialTxtTranslationRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSerialTxtTranslationExportDto>>(), sheetName, fileName);
    }    /// <summary>
    /// 按语言代码和翻译键读取翻译。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 翻译传输对象。
    /// </returns>
    private TaktSerialTxtTranslationDto FindTranslation(string cultureCode, string transKey)
    {
        var code = (cultureCode ?? string.Empty).Trim();
        var key = (transKey ?? string.Empty).Trim();
        return ListAllTranslations().FirstOrDefault(x =>
                string.Equals(x.CultureCode, code, StringComparison.OrdinalIgnoreCase)
                && string.Equals(x.TransKey, key, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("ui.text.translationdoesnotexist2.message");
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
    private static Expression<Func<TaktSerialTxtTranslation, bool>> QueryExpression(TaktSerialTxtTranslationQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtTranslationQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtTranslation>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keyword)) ||
                (x.TransKey != null && x.TransKey.Contains(keyword)) ||
                (x.TransValue != null && x.TransValue.Contains(keyword)) ||
                (x.Module != null && x.Module.Contains(keyword)) ||
                (x.Description != null && x.Description.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.CultureCode))
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(queryDto.CultureCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.TransKey))
            exp = exp.And(x => x.TransKey != null && x.TransKey.Contains(queryDto.TransKey.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.TransValue))
            exp = exp.And(x => x.TransValue != null && x.TransValue.Contains(queryDto.TransValue.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Module))
            exp = exp.And(x => x.Module != null && x.Module.Contains(queryDto.Module.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Description))
            exp = exp.And(x => x.Description != null && x.Description.Contains(queryDto.Description.Trim()));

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
