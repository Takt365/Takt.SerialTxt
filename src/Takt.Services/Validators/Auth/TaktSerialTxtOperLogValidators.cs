// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSerialTxtOperLogValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSerialTxtOperLog 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktSerialTxtOperLog验证器。
/// </summary>
public sealed class TaktSerialTxtOperLogCreateValidator : AbstractValidator<TaktSerialTxtOperLogCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSerialTxtOperLogCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.OperModule)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperUser)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperType)
            .NotEmpty().WithMessage("ui.text.operationtypecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.operationtypecontainsspecialcharacte.invalid");
        RuleFor(x => x.OperMethod)
            .MaximumLength(200).WithMessage("ui.text.n200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.howtooperatecontainsspecialcharacter.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.n100.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.machinenamecontainsspecialcharacters.invalid");
        RuleFor(x => x.SystemInfo)
            .MaximumLength(200).WithMessage("ui.text.n2004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.systeminfocontainsspecialcharactersp.invalid");
        RuleFor(x => x.OsUiCulture)
            .MaximumLength(20).WithMessage("ui.text.ui20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.systemuilanguagecontainsspecialchara.invalid");
        RuleFor(x => x.CpuId)
            .MaximumLength(200).WithMessage("ui.text.cpuid200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.cpuidcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
    }
}

/// <summary>
/// 更新TaktSerialTxtOperLog验证器。
/// </summary>
public sealed class TaktSerialTxtOperLogUpdateValidator : AbstractValidator<TaktSerialTxtOperLogUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSerialTxtOperLogUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.OperModule)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperUser)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperType)
            .NotEmpty().WithMessage("ui.text.operationtypecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.operationtypecontainsspecialcharacte.invalid");
        RuleFor(x => x.OperMethod)
            .MaximumLength(200).WithMessage("ui.text.n200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.howtooperatecontainsspecialcharacter.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.n100.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.machinenamecontainsspecialcharacters.invalid");
        RuleFor(x => x.SystemInfo)
            .MaximumLength(200).WithMessage("ui.text.n2004.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.systeminfocontainsspecialcharactersp.invalid");
        RuleFor(x => x.OsUiCulture)
            .MaximumLength(20).WithMessage("ui.text.ui20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.systemuilanguagecontainsspecialchara.invalid");
        RuleFor(x => x.CpuId)
            .MaximumLength(200).WithMessage("ui.text.cpuid200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.cpuidcontainsspecialcharactersplease.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
        RuleFor(x => x.CreatedIpAddr)
            .MaximumLength(200).WithMessage("ui.text.ip200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.ip.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktSerialTxtOperLog验证器。
/// </summary>
public sealed class TaktSerialTxtOperLogImportValidator : AbstractValidator<TaktSerialTxtOperLogImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSerialTxtOperLogImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.OperModule)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperUser)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OperType)
            .NotEmpty().WithMessage("ui.text.operationtypecannotbeempty.required")
            .MaximumLength(40).WithMessage("ui.text.n40.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.operationtypecontainsspecialcharacte.invalid");
        RuleFor(x => x.OperMethod)
            .MaximumLength(200).WithMessage("ui.text.n200.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.howtooperatecontainsspecialcharacter.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.n100.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.machinenamecontainsspecialcharacters.invalid");
        RuleFor(x => x.CreatedBy)
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.creatorcontainsspecialcharactersplea.invalid");
    }
}
