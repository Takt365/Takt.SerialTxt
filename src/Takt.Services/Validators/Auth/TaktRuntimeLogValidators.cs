// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktRuntimeLogValidators.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktRuntimeLog 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增TaktRuntimeLog验证器。
/// </summary>
public sealed class TaktRuntimeLogCreateValidator : AbstractValidator<TaktRuntimeLogCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktRuntimeLogCreateValidator()
    {
        RuleFor(x => x.Level)
            .NotEmpty().WithMessage("ui.text.loglevelcannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.loglevelcontainsspecialcharactersple.invalid");
        RuleFor(x => x.Message)
            .MaximumLength(4000).WithMessage("ui.text.n4000.invalid");
    }
}

/// <summary>
/// 更新TaktRuntimeLog验证器。
/// </summary>
public sealed class TaktRuntimeLogUpdateValidator : AbstractValidator<TaktRuntimeLogUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktRuntimeLogUpdateValidator()
    {
        RuleFor(x => x.Level)
            .NotEmpty().WithMessage("ui.text.loglevelcannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.n10.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.loglevelcontainsspecialcharactersple.invalid");
        RuleFor(x => x.Message)
            .MaximumLength(4000).WithMessage("ui.text.n4000.invalid");
        RuleFor(x => x.FileName)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfilenamecontainsspecialcharactersplea.invalid");
    }
}

/// <summary>
/// 导入TaktRuntimeLog验证器。
/// </summary>
public sealed class TaktRuntimeLogImportValidator : AbstractValidator<TaktRuntimeLogImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktRuntimeLogImportValidator()
    {
        RuleFor(x => x.FilePath)
            .MaximumLength(500).WithMessage("ui.text.n5006.invalid")
            .Must(value => TaktStringHelper.IsNullOrWhiteSpace(value) || !value.Contains('\0')).WithMessage("ui.text.sourcelogpathcontainsillegalcharacters.message")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.sourcelogpathcontainsspecialcharacterspl.invalid");
    }
}
