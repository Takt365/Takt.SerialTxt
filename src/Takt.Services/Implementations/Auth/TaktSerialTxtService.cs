// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：成品序号上传行 服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Services.Validators;
using SqlSugar;
using System.Linq.Expressions;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Common;
using Takt.Models.Options;
using Takt.Models.Repositories;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 成品序号上传行 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktSerialTxtDtos。
/// </remarks>
public sealed class TaktSerialTxtService : ITaktSerialTxtService
{
    private readonly ITaktRepository<TaktSerialTxt> _serialTxtRepository;

    /// <summary>
    /// 构造成品序号上传行 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktSerialTxtService(ITaktRepository<TaktSerialTxt> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _serialTxtRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询成品序号上传行。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSerialTxtDto>> GetSerialTxtListAsync(TaktSerialTxtQueryDto? query)
    {
        query ??= new TaktSerialTxtQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _serialTxtRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktSerialTxtDto>
        {
            Items = data.Adapt<List<TaktSerialTxtDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条成品序号上传行。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktSerialTxtDto?> GetSerialTxtByIdAsync(long id)
    {
        var entity = await _serialTxtRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktSerialTxtDto>();
    }

    /// <summary>
    /// 新增成品序号上传行。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktSerialTxtDto> CreateSerialTxtAsync(TaktSerialTxtCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktSerialTxt>();
        entity = await _serialTxtRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSerialTxtDto>();
    }

    /// <summary>
    /// 更新成品序号上传行。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktSerialTxtDto> UpdateSerialTxtAsync(TaktSerialTxtUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _serialTxtRepository.GetByIdAsync(dto.Id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        var keptExtField = entity.ExtField;
        var keptRemark = entity.Remark;
        dto.Adapt(entity);
        entity.ExtField ??= keptExtField;
        entity.Remark ??= keptRemark;
        await _serialTxtRepository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSerialTxtDto>();
    }

    /// <summary>
    /// 删除成品序号上传行。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public async Task DeleteSerialTxtAsync(long id)
    {
        await _serialTxtRepository.DeleteAsync(id).ConfigureAwait(false);
    }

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
    public Task<(string fileName, byte[] content)> GetSerialTxtTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _serialTxtRepository.CreateAsync(row.Adapt<TaktSerialTxt>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtAsync(TaktSerialTxtQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _serialTxtRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSerialTxtExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktSerialTxt, bool>> QueryExpression(TaktSerialTxtQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtQueryDto();
        var exp = Expressionable.Create<TaktSerialTxt>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.OutboundDate != null && x.OutboundDate.Contains(keyword)) ||
                (x.DeliveryNo != null && x.DeliveryNo.Contains(keyword)) ||
                (x.LineNumber != null && x.LineNumber.Contains(keyword)) ||
                (x.MaterialCode != null && x.MaterialCode.Contains(keyword)) ||
                (x.TotalQuantity != null && x.TotalQuantity.Contains(keyword)) ||
                (x.SerialCode != null && x.SerialCode.Contains(keyword)) ||
                (x.PackingQuantity != null && x.PackingQuantity.Contains(keyword)) ||
                (x.TransportMode != null && x.TransportMode.Contains(keyword)) ||
                (x.MaterialDescription != null && x.MaterialDescription.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.OutboundDateStart))
            exp = exp.And(x => x.OutboundDate != null && string.Compare(x.OutboundDate, queryDto.OutboundDateStart.Trim()) >= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.OutboundDateEnd))
            exp = exp.And(x => x.OutboundDate != null && string.Compare(x.OutboundDate, queryDto.OutboundDateEnd.Trim()) <= 0);

        if (!string.IsNullOrWhiteSpace(queryDto.DeliveryNo))
            exp = exp.And(x => x.DeliveryNo != null && x.DeliveryNo.Contains(queryDto.DeliveryNo.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.LineNumber))
            exp = exp.And(x => x.LineNumber != null && x.LineNumber.Contains(queryDto.LineNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
            exp = exp.And(x => x.MaterialCode != null && x.MaterialCode.Contains(queryDto.MaterialCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.TotalQuantity))
            exp = exp.And(x => x.TotalQuantity != null && x.TotalQuantity.Contains(queryDto.TotalQuantity.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.SerialCode))
            exp = exp.And(x => x.SerialCode != null && x.SerialCode.Contains(queryDto.SerialCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.PackingQuantity))
            exp = exp.And(x => x.PackingQuantity != null && x.PackingQuantity.Contains(queryDto.PackingQuantity.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.TransportMode))
            exp = exp.And(x => x.TransportMode != null && x.TransportMode.Contains(queryDto.TransportMode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.MaterialDescription))
            exp = exp.And(x => x.MaterialDescription != null && x.MaterialDescription.Contains(queryDto.MaterialDescription.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.ExtField))
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(queryDto.ExtField.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(queryDto.Remark.Trim()));

        return exp.ToExpression();
    }
}