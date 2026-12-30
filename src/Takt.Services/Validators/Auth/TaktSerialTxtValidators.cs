// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSerialTxtValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSerialTxt 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktSerialTxt验证器。
/// </summary>
public sealed class TaktSerialTxtCreateValidator : AbstractValidator<TaktSerialTxtCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktSerialTxtCreateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.OutboundDate)
            .NotEmpty().WithMessage("ui.text.outbounddatecannotbeempty.required")
            .MaximumLength(8).WithMessage("ui.text.n8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.DeliveryNo)
            .NotEmpty().WithMessage("ui.text.deliverynotenocannotbeempty.required")
            .MaximumLength(9).WithMessage("ui.text.n9.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.LineNumber)
            .MaximumLength(3).WithMessage("ui.text.n3.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.linenumbercontainsspecialcharactersp.invalid");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("ui.text.materialcodecannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcodecontainsspecialcharacter.invalid");
        RuleFor(x => x.TotalQuantity)
            .MaximumLength(7).WithMessage("ui.text.n7.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.totalquantitycontainsspecialcharacte.invalid");
        RuleFor(x => x.SerialCode)
            .NotEmpty().WithMessage("ui.text.serialnumbercannotbeempty.required")
            .MaximumLength(7).WithMessage("ui.text.n72.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.serialnumbercontainsspecialcharacter.invalid");
        RuleFor(x => x.PackingQuantity)
            .MaximumLength(3).WithMessage("ui.text.n32.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.packingquantitycontainsspecialcharac.invalid");
        RuleFor(x => x.TransportMode)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodcontainsspecialc.invalid");
        RuleFor(x => x.MaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialdescriptioncontainsspecialch.invalid");
    }
}

/// <summary>
/// 更新TaktSerialTxt验证器。
/// </summary>
public sealed class TaktSerialTxtUpdateValidator : AbstractValidator<TaktSerialTxtUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktSerialTxtUpdateValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.OutboundDate)
            .NotEmpty().WithMessage("ui.text.outbounddatecannotbeempty.required")
            .MaximumLength(8).WithMessage("ui.text.n8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.DeliveryNo)
            .NotEmpty().WithMessage("ui.text.deliverynotenocannotbeempty.required")
            .MaximumLength(9).WithMessage("ui.text.n9.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.LineNumber)
            .MaximumLength(3).WithMessage("ui.text.n3.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.linenumbercontainsspecialcharactersp.invalid");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("ui.text.materialcodecannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcodecontainsspecialcharacter.invalid");
        RuleFor(x => x.TotalQuantity)
            .MaximumLength(7).WithMessage("ui.text.n7.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.totalquantitycontainsspecialcharacte.invalid");
        RuleFor(x => x.SerialCode)
            .NotEmpty().WithMessage("ui.text.serialnumbercannotbeempty.required")
            .MaximumLength(7).WithMessage("ui.text.n72.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.serialnumbercontainsspecialcharacter.invalid");
        RuleFor(x => x.PackingQuantity)
            .MaximumLength(3).WithMessage("ui.text.n32.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.packingquantitycontainsspecialcharac.invalid");
        RuleFor(x => x.TransportMode)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodcontainsspecialc.invalid");
        RuleFor(x => x.MaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialdescriptioncontainsspecialch.invalid");
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
    }
}

/// <summary>
/// 导入TaktSerialTxt验证器。
/// </summary>
public sealed class TaktSerialTxtImportValidator : AbstractValidator<TaktSerialTxtImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktSerialTxtImportValidator()
    {
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.remarkcontainsspecialcharacterspleaserev.invalid");
        RuleFor(x => x.OutboundDate)
            .NotEmpty().WithMessage("ui.text.outbounddatecannotbeempty.required")
            .MaximumLength(8).WithMessage("ui.text.n8.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingdatecontainsspecialcharacter.invalid");
        RuleFor(x => x.DeliveryNo)
            .NotEmpty().WithMessage("ui.text.deliverynotenocannotbeempty.required")
            .MaximumLength(9).WithMessage("ui.text.n9.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.shippingordernumbercontainsspecialch.invalid");
        RuleFor(x => x.LineNumber)
            .MaximumLength(3).WithMessage("ui.text.n3.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.linenumbercontainsspecialcharactersp.invalid");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("ui.text.materialcodecannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n102.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialcodecontainsspecialcharacter.invalid");
        RuleFor(x => x.TotalQuantity)
            .MaximumLength(7).WithMessage("ui.text.n7.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.totalquantitycontainsspecialcharacte.invalid");
        RuleFor(x => x.SerialCode)
            .NotEmpty().WithMessage("ui.text.serialnumbercannotbeempty.required")
            .MaximumLength(7).WithMessage("ui.text.n72.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.serialnumbercontainsspecialcharacter.invalid");
        RuleFor(x => x.PackingQuantity)
            .MaximumLength(3).WithMessage("ui.text.n32.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.packingquantitycontainsspecialcharac.invalid");
        RuleFor(x => x.TransportMode)
            .MaximumLength(20).WithMessage("ui.text.n2011.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.transportationmethodcontainsspecialc.invalid");
        RuleFor(x => x.MaterialDescription)
            .MaximumLength(40).WithMessage("ui.text.n402.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.materialdescriptioncontainsspecialch.invalid");
    }
}
