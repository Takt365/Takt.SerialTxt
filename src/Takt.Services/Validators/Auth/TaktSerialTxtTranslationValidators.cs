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
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text699d4768.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text6a66a379.invalid");
        RuleFor(x => x.LanguageCode)
            .NotEmpty().WithMessage("ui.text.text47704c35.required")
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageCodePattern).WithMessage("ui.text.text6c71659c.invalid");
        RuleFor(x => x.TransKey)
            .NotEmpty().WithMessage("ui.text.text64ffc1a.required")
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationkeycontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.TransKeyPattern).WithMessage("ui.text.text5ff0c92d.invalid");
        RuleFor(x => x.TransValue)
            .MaximumLength(2000).WithMessage("ui.text.n2000.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationvaluecontainsspecialchara.invalid")
            .Matches(TaktRegexHelper.TransValuePattern).WithMessage("ui.text.text60e3763b.invalid");
        RuleFor(x => x.Module)
            .MaximumLength(50).WithMessage("ui.text.n506.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modulecontainsspecialcharacterspleas.invalid");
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
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text699d4768.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text6a66a379.invalid");
        RuleFor(x => x.LanguageCode)
            .NotEmpty().WithMessage("ui.text.text47704c35.required")
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageCodePattern).WithMessage("ui.text.text6c71659c.invalid");
        RuleFor(x => x.TransKey)
            .NotEmpty().WithMessage("ui.text.text64ffc1a.required")
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationkeycontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.TransKeyPattern).WithMessage("ui.text.text5ff0c92d.invalid");
        RuleFor(x => x.TransValue)
            .MaximumLength(2000).WithMessage("ui.text.n2000.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationvaluecontainsspecialchara.invalid")
            .Matches(TaktRegexHelper.TransValuePattern).WithMessage("ui.text.text60e3763b.invalid");
        RuleFor(x => x.Module)
            .MaximumLength(50).WithMessage("ui.text.n506.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modulecontainsspecialcharacterspleas.invalid");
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
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text699d4768.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.text6a66a379.invalid");
        RuleFor(x => x.LanguageCode)
            .NotEmpty().WithMessage("ui.text.text47704c35.required")
            .MaximumLength(20).WithMessage("ui.text.n209.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.languagecodecontainsspecialcharacter.invalid")
            .Matches(TaktRegexHelper.LanguageCodePattern).WithMessage("ui.text.text6c71659c.invalid");
        RuleFor(x => x.TransKey)
            .NotEmpty().WithMessage("ui.text.text64ffc1a.required")
            .MaximumLength(500).WithMessage("ui.text.n5003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationkeycontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.TransKeyPattern).WithMessage("ui.text.text5ff0c92d.invalid");
        RuleFor(x => x.TransValue)
            .MaximumLength(2000).WithMessage("ui.text.n2000.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.translationvaluecontainsspecialchara.invalid")
            .Matches(TaktRegexHelper.TransValuePattern).WithMessage("ui.text.text60e3763b.invalid");
        RuleFor(x => x.Module)
            .MaximumLength(50).WithMessage("ui.text.n506.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.modulecontainsspecialcharacterspleas.invalid");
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
