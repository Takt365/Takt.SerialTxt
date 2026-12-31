// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSerialTxtTranslationValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSerialTxtTranslation 新增、更新、导入 FluentValidation 验证器。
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
/// 新增TaktSerialTxtTranslation验证器。
/// </summary>
public sealed class TaktSerialTxtTranslationCreateValidator : AbstractValidator<TaktSerialTxtTranslationCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSerialTxtTranslationCreateValidator()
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
        RuleFor(x => x.TransKey)
            .NotEmpty().WithMessage("ui.text.translationkeycannotbeempty.required")
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationkeycontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.TransKeyPattern).WithMessage("ui.text.translationkeyformatisinvalid.invalid");
        RuleFor(x => x.TransValue)
            .MaximumLength(2000).WithMessage("ui.text.n2000.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationvaluecontainsspecialchara.invalid")
            .Matches(TaktRegexHelper.TransValuePattern).WithMessage("ui.text.translationvalueformatisinvalid.invalid");
        RuleFor(x => x.Module)
            .MaximumLength(50).WithMessage("ui.text.n506.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modulecontainsspecialcharacterspleas.invalid")
            .Must(value => string.IsNullOrWhiteSpace(value) || TaktTransModuleDict.Contains(value.Trim())).WithMessage("ui.text.module.invalid");
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("ui.text.n5004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.descriptioncontainsspecialcharacters.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}

/// <summary>
/// 更新TaktSerialTxtTranslation验证器。
/// </summary>
public sealed class TaktSerialTxtTranslationUpdateValidator : AbstractValidator<TaktSerialTxtTranslationUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSerialTxtTranslationUpdateValidator()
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
        RuleFor(x => x.TransKey)
            .NotEmpty().WithMessage("ui.text.translationkeycannotbeempty.required")
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationkeycontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.TransKeyPattern).WithMessage("ui.text.translationkeyformatisinvalid.invalid");
        RuleFor(x => x.TransValue)
            .MaximumLength(2000).WithMessage("ui.text.n2000.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationvaluecontainsspecialchara.invalid")
            .Matches(TaktRegexHelper.TransValuePattern).WithMessage("ui.text.translationvalueformatisinvalid.invalid");
        RuleFor(x => x.Module)
            .MaximumLength(50).WithMessage("ui.text.n506.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modulecontainsspecialcharacterspleas.invalid")
            .Must(value => string.IsNullOrWhiteSpace(value) || TaktTransModuleDict.Contains(value.Trim())).WithMessage("ui.text.module.invalid");
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("ui.text.n5004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.descriptioncontainsspecialcharacters.invalid");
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
/// 导入TaktSerialTxtTranslation验证器。
/// </summary>
public sealed class TaktSerialTxtTranslationImportValidator : AbstractValidator<TaktSerialTxtTranslationImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSerialTxtTranslationImportValidator()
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
        RuleFor(x => x.TransKey)
            .NotEmpty().WithMessage("ui.text.translationkeycannotbeempty.required")
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationkeycontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.TransKeyPattern).WithMessage("ui.text.translationkeyformatisinvalid.invalid");
        RuleFor(x => x.TransValue)
            .MaximumLength(2000).WithMessage("ui.text.n2000.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationvaluecontainsspecialchara.invalid")
            .Matches(TaktRegexHelper.TransValuePattern).WithMessage("ui.text.translationvalueformatisinvalid.invalid");
        RuleFor(x => x.Module)
            .MaximumLength(50).WithMessage("ui.text.n506.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modulecontainsspecialcharacterspleas.invalid")
            .Must(value => string.IsNullOrWhiteSpace(value) || TaktTransModuleDict.Contains(value.Trim())).WithMessage("ui.text.module.invalid");
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("ui.text.n5004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.descriptioncontainsspecialcharacters.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}
