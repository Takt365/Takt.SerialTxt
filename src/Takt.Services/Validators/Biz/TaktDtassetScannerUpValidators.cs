// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Biz
// 文件名称：TaktDtassetScannerUpValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDtassetScannerUp 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Biz;
using Takt.Models.Security;

namespace Takt.Services.Validators.Biz;

/// <summary>
/// 新增TaktDtassetScannerUp验证器。
/// </summary>
public sealed class TaktDtassetScannerUpCreateValidator : AbstractValidator<TaktDtassetScannerUpCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDtassetScannerUpCreateValidator()
    {
        RuleFor(x => x.Outs001)
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.Outs002)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.Outs003)
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Outs004)
            .NotEmpty().WithMessage("ui.text.outboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.Outs005)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Outs006)
            .NotEmpty().WithMessage("ui.text.expandedintermediateserialnocannotbeempt.required")
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.expandedmiddlesequencenumbercontains.invalid");
        RuleFor(x => x.Outs007)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outbounddestinationcodecontainsspeci.invalid");
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostipcontainsspecialcharact.invalid");
        RuleFor(x => x.OutHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostmaccontainsspecialcharac.invalid");
        RuleFor(x => x.OutUser)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundusercontainsspecialcharacter.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
        RuleFor(x => x.StudfChar1)
            .MaximumLength(20).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter1containsspecialcha.invalid");
        RuleFor(x => x.StudfChar2)
            .MaximumLength(20).WithMessage("ui.text.n220.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter2containsspecialcha.invalid");
        RuleFor(x => x.StudfChar3)
            .MaximumLength(20).WithMessage("ui.text.n320.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter3containsspecialcha.invalid");
        RuleFor(x => x.StudfChar4)
            .MaximumLength(20).WithMessage("ui.text.n420.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter4containsspecialcha.invalid");
    }
}

/// <summary>
/// 更新TaktDtassetScannerUp验证器。
/// </summary>
public sealed class TaktDtassetScannerUpUpdateValidator : AbstractValidator<TaktDtassetScannerUpUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDtassetScannerUpUpdateValidator()
    {
        RuleFor(x => x.Outs001)
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.Outs002)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.Outs003)
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Outs004)
            .NotEmpty().WithMessage("ui.text.outboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.Outs005)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Outs006)
            .NotEmpty().WithMessage("ui.text.expandedintermediateserialnocannotbeempt.required")
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.expandedmiddlesequencenumbercontains.invalid");
        RuleFor(x => x.Outs007)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outbounddestinationcodecontainsspeci.invalid");
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostipcontainsspecialcharact.invalid");
        RuleFor(x => x.OutHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostmaccontainsspecialcharac.invalid");
        RuleFor(x => x.OutUser)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundusercontainsspecialcharacter.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
        RuleFor(x => x.StudfChar1)
            .MaximumLength(20).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter1containsspecialcha.invalid");
        RuleFor(x => x.StudfChar2)
            .MaximumLength(20).WithMessage("ui.text.n220.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter2containsspecialcha.invalid");
        RuleFor(x => x.StudfChar3)
            .MaximumLength(20).WithMessage("ui.text.n320.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter3containsspecialcha.invalid");
        RuleFor(x => x.StudfChar4)
            .MaximumLength(20).WithMessage("ui.text.n420.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter4containsspecialcha.invalid");
        RuleFor(x => x.OriginalOuts004)
            .NotEmpty().WithMessage("ui.text.originaloutboundserialnocannotbeempty.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originaloutboundserialnocontainsspecialc.invalid");
        RuleFor(x => x.OriginalOuts006)
            .NotEmpty().WithMessage("ui.text.originalintermediateserialnocannotbeempt.required")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.originalintermediateserialnocontainsspec.invalid");
    }
}

/// <summary>
/// 导入TaktDtassetScannerUp验证器。
/// </summary>
public sealed class TaktDtassetScannerUpImportValidator : AbstractValidator<TaktDtassetScannerUpImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDtassetScannerUpImportValidator()
    {
        RuleFor(x => x.Outs001)
            .MaximumLength(20).WithMessage("ui.text.n20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.Outs002)
            .MaximumLength(50).WithMessage("ui.text.n502.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.Outs003)
            .MaximumLength(50).WithMessage("ui.text.n508.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.destinationcontainsspecialcharacters.invalid");
        RuleFor(x => x.Outs004)
            .NotEmpty().WithMessage("ui.text.outboundserialnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n504.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundserialnumbercontainsspecialc.invalid");
        RuleFor(x => x.Outs005)
            .NotEmpty().WithMessage("ui.text.itemnocannotbeempty.required")
            .MaximumLength(50).WithMessage("ui.text.n507.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.productnumbercontainsspecialcharacte.invalid");
        RuleFor(x => x.Outs006)
            .NotEmpty().WithMessage("ui.text.expandedintermediateserialnocannotbeempt.required")
            .MaximumLength(50).WithMessage("ui.text.n5010.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.expandedmiddlesequencenumbercontains.invalid");
        RuleFor(x => x.Outs007)
            .MaximumLength(50).WithMessage("ui.text.n503.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outbounddestinationcodecontainsspeci.invalid");
        RuleFor(x => x.OutSysUid)
            .MaximumLength(20).WithMessage("ui.text.n203.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundsystemidentificationcontains.invalid");
        RuleFor(x => x.OutHostName)
            .MaximumLength(20).WithMessage("ui.text.n205.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostnamecontainsspecialchara.invalid");
        RuleFor(x => x.OutHostIp)
            .MaximumLength(20).WithMessage("ui.text.ip20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostipcontainsspecialcharact.invalid");
        RuleFor(x => x.OutHostMac)
            .MaximumLength(20).WithMessage("ui.text.mac20.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundhostmaccontainsspecialcharac.invalid");
        RuleFor(x => x.OutUser)
            .MaximumLength(20).WithMessage("ui.text.n204.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.outboundusercontainsspecialcharacter.invalid");
        RuleFor(x => x.OutDateTime)
            .MaximumLength(20).WithMessage("ui.text.n202.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.deliverytimecontainsspecialcharacter.invalid");
        RuleFor(x => x.StudfChar1)
            .MaximumLength(20).WithMessage("ui.text.n120.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter1containsspecialcha.invalid");
        RuleFor(x => x.StudfChar2)
            .MaximumLength(20).WithMessage("ui.text.n220.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter2containsspecialcha.invalid");
        RuleFor(x => x.StudfChar3)
            .MaximumLength(20).WithMessage("ui.text.n320.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter3containsspecialcha.invalid");
        RuleFor(x => x.StudfChar4)
            .MaximumLength(20).WithMessage("ui.text.n420.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extendedcharacter4containsspecialcha.invalid");
    }
}
