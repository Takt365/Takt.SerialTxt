// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSerialTxtRoleMenuValidators.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSerialTxtRoleMenu 新增、更新、导入 FluentValidation 验证器。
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
/// 新增TaktSerialTxtRoleMenu验证器。
/// </summary>
public sealed class TaktSerialTxtRoleMenuCreateValidator : AbstractValidator<TaktSerialTxtRoleMenuCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSerialTxtRoleMenuCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.RoleCode)
            .NotEmpty().WithMessage("ui.text.rolecodecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n206.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.rolecodecontainsspecialcharactersple.invalid")
            .Matches(TaktRegexHelper.RoleCodePattern).WithMessage("ui.text.rolecodeformatisinvalid.invalid");
        RuleFor(x => x.MenuCode)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuCodePattern).WithMessage("ui.text.menucode.invalid");
        RuleFor(x => x.IsGranted)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n015.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}

/// <summary>
/// 更新TaktSerialTxtRoleMenu验证器。
/// </summary>
public sealed class TaktSerialTxtRoleMenuUpdateValidator : AbstractValidator<TaktSerialTxtRoleMenuUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSerialTxtRoleMenuUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.RoleCode)
            .NotEmpty().WithMessage("ui.text.rolecodecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n206.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.rolecodecontainsspecialcharactersple.invalid")
            .Matches(TaktRegexHelper.RoleCodePattern).WithMessage("ui.text.rolecodeformatisinvalid.invalid");
        RuleFor(x => x.MenuCode)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuCodePattern).WithMessage("ui.text.menucode.invalid");
        RuleFor(x => x.IsGranted)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n015.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktSerialTxtRoleMenu验证器。
/// </summary>
public sealed class TaktSerialTxtRoleMenuImportValidator : AbstractValidator<TaktSerialTxtRoleMenuImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSerialTxtRoleMenuImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.RoleCode)
            .NotEmpty().WithMessage("ui.text.rolecodecannotbeempty2.required")
            .MaximumLength(20).WithMessage("ui.text.n206.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.rolecodecontainsspecialcharactersple.invalid")
            .Matches(TaktRegexHelper.RoleCodePattern).WithMessage("ui.text.rolecodeformatisinvalid.invalid");
        RuleFor(x => x.MenuCode)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuCodePattern).WithMessage("ui.text.menucode.invalid");
        RuleFor(x => x.IsGranted)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n015.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}
