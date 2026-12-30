// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSerialTxtUserValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSerialTxtUser 新增、更新、导入 FluentValidation 验证器。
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
/// 新增TaktSerialTxtUser验证器。
/// </summary>
public sealed class TaktSerialTxtUserCreateValidator : AbstractValidator<TaktSerialTxtUserCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSerialTxtUserCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.UserCode)
            .NotEmpty().WithMessage("ui.text.usernamecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usernamecontainsspecialcharactersple.invalid")
            .Matches(TaktRegexHelper.UserNamePattern).WithMessage("ui.text.usernameformatisinvalid.invalid");
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("ui.text.displaynamecannotbeempty2.required")
            .MaximumLength(100).WithMessage("ui.text.n1003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.displaynamecontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.DisplayNamePattern).WithMessage("ui.text.displaynameformatisinvalid.invalid");
        RuleFor(x => x.NickName)
            .NotEmpty().WithMessage("ui.text.nicknamecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.nicknamecannotexceed.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.nicknamecontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.NickNamePattern).WithMessage("ui.text.nickname.invalid");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("ui.text.emailcannotbeempty.required")
            .MaximumLength(200).WithMessage("ui.text.n2003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.emailcontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.EmailPattern).WithMessage("ui.text.email.invalid");
        RuleFor(x => x.UserType)
            .NotEmpty().WithMessage("ui.text.usertypecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usertypecontainsspecialcharactersple.invalid");
        RuleFor(x => x.PasswordHash)
            .MaximumLength(200).WithMessage("ui.text.n2003.invalid");
        RuleFor(x => x.Avatar)
            .MaximumLength(500).WithMessage("ui.text.n5005.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.avatarcontainsspecialcharacterspleas.invalid");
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
/// 更新TaktSerialTxtUser验证器。
/// </summary>
public sealed class TaktSerialTxtUserUpdateValidator : AbstractValidator<TaktSerialTxtUserUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSerialTxtUserUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.UserCode)
            .NotEmpty().WithMessage("ui.text.usernamecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usernamecontainsspecialcharactersple.invalid")
            .Matches(TaktRegexHelper.UserNamePattern).WithMessage("ui.text.usernameformatisinvalid.invalid");
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("ui.text.displaynamecannotbeempty2.required")
            .MaximumLength(100).WithMessage("ui.text.n1003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.displaynamecontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.DisplayNamePattern).WithMessage("ui.text.displaynameformatisinvalid.invalid");
        RuleFor(x => x.NickName)
            .NotEmpty().WithMessage("ui.text.nicknamecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.nicknamecannotexceed.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.nicknamecontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.NickNamePattern).WithMessage("ui.text.nickname.invalid");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("ui.text.emailcannotbeempty.required")
            .MaximumLength(200).WithMessage("ui.text.n2003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.emailcontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.EmailPattern).WithMessage("ui.text.email.invalid");
        RuleFor(x => x.UserType)
            .NotEmpty().WithMessage("ui.text.usertypecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usertypecontainsspecialcharactersple.invalid");
        RuleFor(x => x.PasswordHash)
            .MaximumLength(200).WithMessage("ui.text.n2003.invalid");
        RuleFor(x => x.Avatar)
            .MaximumLength(500).WithMessage("ui.text.n5005.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.avatarcontainsspecialcharacterspleas.invalid");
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
/// 导入TaktSerialTxtUser验证器。
/// </summary>
public sealed class TaktSerialTxtUserImportValidator : AbstractValidator<TaktSerialTxtUserImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSerialTxtUserImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.UserCode)
            .NotEmpty().WithMessage("ui.text.usernamecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usernamecontainsspecialcharactersple.invalid")
            .Matches(TaktRegexHelper.UserNamePattern).WithMessage("ui.text.usernameformatisinvalid.invalid");
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("ui.text.displaynamecannotbeempty2.required")
            .MaximumLength(100).WithMessage("ui.text.n1003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.displaynamecontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.DisplayNamePattern).WithMessage("ui.text.displaynameformatisinvalid.invalid");
        RuleFor(x => x.NickName)
            .NotEmpty().WithMessage("ui.text.nicknamecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.nicknamecannotexceed.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.nicknamecontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.NickNamePattern).WithMessage("ui.text.nickname.invalid");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("ui.text.emailcannotbeempty.required")
            .MaximumLength(200).WithMessage("ui.text.n2003.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.emailcontainsspecialcharacters.invalid")
            .Matches(TaktRegexHelper.EmailPattern).WithMessage("ui.text.email.invalid");
        RuleFor(x => x.UserType)
            .NotEmpty().WithMessage("ui.text.usertypecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n208.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.usertypecontainsspecialcharactersple.invalid");
        RuleFor(x => x.PasswordHash)
            .MaximumLength(200).WithMessage("ui.text.n2003.invalid");
        RuleFor(x => x.Avatar)
            .MaximumLength(500).WithMessage("ui.text.n5005.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.avatarcontainsspecialcharacterspleas.invalid");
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
