// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktSerialTxtLoginLogValidators.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktSerialTxtLoginLog 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增登录日志验证器。
/// </summary>
public sealed class TaktSerialTxtLoginLogCreateValidator : AbstractValidator<TaktSerialTxtLoginLogCreateDto>
{
    /// <summary>
    /// 配置校验规则。
    /// </summary>
    public TaktSerialTxtLoginLogCreateValidator()
    {
        RuleFor(x => x.UserCode)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid");
        RuleFor(x => x.SystemUser)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LoginType)
            .NotEmpty().WithMessage("ui.text.logtype.required")
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LoginStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.logstatus.invalid");
        RuleFor(x => x.LoginIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.SessionId)
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.HostName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MacAddr)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.CpuId)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.SystemInfo)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OsUiCulture)
            .MaximumLength(20).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Framework)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.AppVersion)
            .MaximumLength(50).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
    }
}

/// <summary>
/// 更新登录日志验证器。
/// </summary>
public sealed class TaktSerialTxtLoginLogUpdateValidator : AbstractValidator<TaktSerialTxtLoginLogUpdateDto>
{
    /// <summary>
    /// 配置校验规则。
    /// </summary>
    public TaktSerialTxtLoginLogUpdateValidator()
    {
        RuleFor(x => x.UserCode)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid");
        RuleFor(x => x.SystemUser)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LoginType)
            .NotEmpty().WithMessage("ui.text.logtype.required")
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LoginStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.logstatus.invalid");
        RuleFor(x => x.LoginIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.SessionId)
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.HostName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MacAddr)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.CpuId)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.SystemInfo)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OsUiCulture)
            .MaximumLength(20).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Framework)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.AppVersion)
            .MaximumLength(50).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
    }
}

/// <summary>
/// 导入登录日志验证器。
/// </summary>
public sealed class TaktSerialTxtLoginLogImportValidator : AbstractValidator<TaktSerialTxtLoginLogImportDto>
{
    /// <summary>
    /// 配置校验规则。
    /// </summary>
    public TaktSerialTxtLoginLogImportValidator()
    {
        RuleFor(x => x.UserCode)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid");
        RuleFor(x => x.SystemUser)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LoginType)
            .NotEmpty().WithMessage("ui.text.logtype.required")
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LoginStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.logstatus.invalid");
        RuleFor(x => x.LoginIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.SessionId)
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.HostName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MacAddr)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.CpuId)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.SystemInfo)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.OsUiCulture)
            .MaximumLength(20).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Framework)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.AppVersion)
            .MaximumLength(50).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
    }
}
