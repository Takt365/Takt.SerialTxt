// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSerialTxtMenuValidators.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSerialTxtMenu 新增、更新、导入 FluentValidation 验证器。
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
/// 新增TaktSerialTxtMenu验证器。
/// </summary>
public sealed class TaktSerialTxtMenuCreateValidator : AbstractValidator<TaktSerialTxtMenuCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSerialTxtMenuCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.MenuCode)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuCodePattern).WithMessage("ui.text.menucode.invalid");
        RuleFor(x => x.MenuName)
            .NotEmpty().WithMessage("ui.text.menunamecannotbeempty.required")
            .MaximumLength(100).WithMessage("ui.text.n1002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissionnamecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuNamePattern).WithMessage("ui.text.menunameformatisinvalid.invalid");
        RuleFor(x => x.MenuType)
            .NotEmpty().WithMessage("ui.text.menutypecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissiontypecontainsspecialcharact.invalid");
        RuleFor(x => x.Permission)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.PermCodePattern).WithMessage("ui.text.permissioncodeformatisinvalid.invalid");
        RuleFor(x => x.ParentId)
            .GreaterThanOrEqualTo(1).WithMessage("ui.text.parentid.invalid");
        RuleFor(x => x.I18nKey)
            .MaximumLength(120).WithMessage("ui.text.i18nkey.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.i18nkey.invalid");
        RuleFor(x => x.Icon)
            .MaximumLength(40).WithMessage("ui.text.menuicon.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.menuicon.invalid");
        RuleFor(x => x.RoutePath)
            .MaximumLength(80).WithMessage("ui.text.routepath.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.routepath.invalid");
        RuleFor(x => x.IsVisible)
            .InclusiveBetween(0, 1).WithMessage("ui.text.isvisible.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}

/// <summary>
/// 更新TaktSerialTxtMenu验证器。
/// </summary>
public sealed class TaktSerialTxtMenuUpdateValidator : AbstractValidator<TaktSerialTxtMenuUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSerialTxtMenuUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.MenuCode)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuCodePattern).WithMessage("ui.text.menucode.invalid");
        RuleFor(x => x.MenuName)
            .NotEmpty().WithMessage("ui.text.menunamecannotbeempty.required")
            .MaximumLength(100).WithMessage("ui.text.n1002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissionnamecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuNamePattern).WithMessage("ui.text.menunameformatisinvalid.invalid");
        RuleFor(x => x.MenuType)
            .NotEmpty().WithMessage("ui.text.menutypecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissiontypecontainsspecialcharact.invalid");
        RuleFor(x => x.Permission)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.PermCodePattern).WithMessage("ui.text.permissioncodeformatisinvalid.invalid");
        RuleFor(x => x.ParentId)
            .GreaterThanOrEqualTo(1).WithMessage("ui.text.parentid.invalid");
        RuleFor(x => x.I18nKey)
            .MaximumLength(120).WithMessage("ui.text.i18nkey.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.i18nkey.invalid");
        RuleFor(x => x.Icon)
            .MaximumLength(40).WithMessage("ui.text.menuicon.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.menuicon.invalid");
        RuleFor(x => x.RoutePath)
            .MaximumLength(80).WithMessage("ui.text.routepath.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.routepath.invalid");
        RuleFor(x => x.IsVisible)
            .InclusiveBetween(0, 1).WithMessage("ui.text.isvisible.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktSerialTxtMenu验证器。
/// </summary>
public sealed class TaktSerialTxtMenuImportValidator : AbstractValidator<TaktSerialTxtMenuImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSerialTxtMenuImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.MenuCode)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuCodePattern).WithMessage("ui.text.menucode.invalid");
        RuleFor(x => x.MenuName)
            .NotEmpty().WithMessage("ui.text.menunamecannotbeempty.required")
            .MaximumLength(100).WithMessage("ui.text.n1002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissionnamecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.MenuNamePattern).WithMessage("ui.text.menunameformatisinvalid.invalid");
        RuleFor(x => x.MenuType)
            .NotEmpty().WithMessage("ui.text.menutypecannotbeempty.required")
            .MaximumLength(20).WithMessage("ui.text.n207.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissiontypecontainsspecialcharact.invalid");
        RuleFor(x => x.Permission)
            .NotEmpty().WithMessage("ui.text.permissioncodecannotbeempty.required")
            .MaximumLength(80).WithMessage("ui.text.n803.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.permissioncodecontainsspecialcharact.invalid")
            .Matches(TaktRegexHelper.PermCodePattern).WithMessage("ui.text.permissioncodeformatisinvalid.invalid");
        RuleFor(x => x.ParentId)
            .GreaterThanOrEqualTo(1).WithMessage("ui.text.parentid.invalid");
        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("ui.text.n0.message");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n014.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}
