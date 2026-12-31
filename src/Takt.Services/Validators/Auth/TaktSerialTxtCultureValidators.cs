// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSerialTxtCultureValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSerialTxtCulture 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Helpers;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktSerialTxtCulture验证器。
/// </summary>
public sealed class TaktSerialTxtCultureCreateValidator : AbstractValidator<TaktSerialTxtCultureCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSerialTxtCultureCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("ui.text.culturecodecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.culturecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.CultureCodePattern).WithMessage("ui.text.culturecodeformatisinvalid.invalid");
        RuleFor(x => x.CultureName)
            .NotEmpty().WithMessage("ui.text.culturenamecannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n509.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.culturenamecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.CultureNamePattern).WithMessage("ui.text.culturenameformatisinvalid.invalid");
        RuleFor(x => x.NativeName)
            .MaximumLength(50).WithMessage("ui.text.n50.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.localnamecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.CultureIcon)
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
                        .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.cultureiconcontainsspecialcharacter.invalid");
        RuleFor(x => x.DateFormat)
            .NotEmpty().WithMessage("ui.text.dateformat.required")
            .MaximumLength(50).WithMessage("ui.text.dateformat.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.dateformatcontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktDateFormatDict.Contains(value)).WithMessage("ui.text.dateformat.invalid");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("ui.text.currencycode.required")
            .MaximumLength(10).WithMessage("ui.text.currencycode.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.currencycodecontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktCurrencyDict.Contains(value)).WithMessage("ui.text.currencycode.invalid");
        RuleFor(x => x.Calendar)
            .NotEmpty().WithMessage("ui.text.calendar.required")
            .MaximumLength(50).WithMessage("ui.text.calendar.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.calendarcontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktCalendarDict.Contains(value)).WithMessage("ui.text.calendar.invalid");
        RuleFor(x => x.IsDefault)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n012.invalid");
        RuleFor(x => x.IsBuiltin)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n013.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}

/// <summary>
/// 更新TaktSerialTxtCulture验证器。
/// </summary>
public sealed class TaktSerialTxtCultureUpdateValidator : AbstractValidator<TaktSerialTxtCultureUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSerialTxtCultureUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("ui.text.culturecodecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.culturecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.CultureCodePattern).WithMessage("ui.text.culturecodeformatisinvalid.invalid");
        RuleFor(x => x.CultureName)
            .NotEmpty().WithMessage("ui.text.culturenamecannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n509.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.culturenamecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.CultureNamePattern).WithMessage("ui.text.culturenameformatisinvalid.invalid");
        RuleFor(x => x.NativeName)
            .MaximumLength(50).WithMessage("ui.text.n50.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.localnamecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.CultureIcon)
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
                        .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.cultureiconcontainsspecialcharacter.invalid");
        RuleFor(x => x.DateFormat)
            .NotEmpty().WithMessage("ui.text.dateformat.required")
            .MaximumLength(50).WithMessage("ui.text.dateformat.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.dateformatcontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktDateFormatDict.Contains(value)).WithMessage("ui.text.dateformat.invalid");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("ui.text.currencycode.required")
            .MaximumLength(10).WithMessage("ui.text.currencycode.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.currencycodecontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktCurrencyDict.Contains(value)).WithMessage("ui.text.currencycode.invalid");
        RuleFor(x => x.Calendar)
            .NotEmpty().WithMessage("ui.text.calendar.required")
            .MaximumLength(50).WithMessage("ui.text.calendar.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.calendarcontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktCalendarDict.Contains(value)).WithMessage("ui.text.calendar.invalid");
        RuleFor(x => x.IsDefault)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n012.invalid");
        RuleFor(x => x.IsBuiltin)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n013.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktSerialTxtCulture验证器。
/// </summary>
public sealed class TaktSerialTxtCultureImportValidator : AbstractValidator<TaktSerialTxtCultureImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSerialTxtCultureImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("ui.text.culturecodecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.culturecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.CultureCodePattern).WithMessage("ui.text.culturecodeformatisinvalid.invalid");
        RuleFor(x => x.CultureName)
            .NotEmpty().WithMessage("ui.text.culturenamecannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n509.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.culturenamecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.CultureNamePattern).WithMessage("ui.text.culturenameformatisinvalid.invalid");
        RuleFor(x => x.NativeName)
            .MaximumLength(50).WithMessage("ui.text.n50.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.localnamecontainsspecialcharacterspl.invalid");
        RuleFor(x => x.CultureIcon)
            .MaximumLength(20).WithMessage("ui.text.n2010.invalid")
                        .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.cultureiconcontainsspecialcharacter.invalid");
        RuleFor(x => x.DateFormat)
            .NotEmpty().WithMessage("ui.text.dateformat.required")
            .MaximumLength(50).WithMessage("ui.text.dateformat.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.dateformatcontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktDateFormatDict.Contains(value)).WithMessage("ui.text.dateformat.invalid");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("ui.text.currencycode.required")
            .MaximumLength(10).WithMessage("ui.text.currencycode.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.currencycodecontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktCurrencyDict.Contains(value)).WithMessage("ui.text.currencycode.invalid");
        RuleFor(x => x.Calendar)
            .NotEmpty().WithMessage("ui.text.calendar.required")
            .MaximumLength(50).WithMessage("ui.text.calendar.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.calendarcontainsspecialcharacter.invalid")
            .Must(value => string.IsNullOrEmpty(value) || TaktCalendarDict.Contains(value)).WithMessage("ui.text.calendar.invalid");
        RuleFor(x => x.IsDefault)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n012.invalid");
        RuleFor(x => x.IsBuiltin)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n013.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}
