// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Validators
// 文件名称：TaktDtoValidator.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：执行新增、更新、导入传输对象的 FluentValidation 校验。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.Concurrent;
using FluentValidation;
using Mapster;

namespace Takt.Services.Validators;

/// <summary>
/// 传输对象校验入口。
/// </summary>
/// <remarks>
/// 按传输对象类型查找 FluentValidation 验证器。校验失败时抛出 InvalidOperationException。
/// </remarks>
public static class TaktDtoValidator
{
    private static readonly ConcurrentDictionary<Type, IValidator> Validators = new();
    private static readonly Lazy<Dictionary<Type, Type>> ValidatorTypes = new(LoadValidatorTypes);

    /// <summary>
    /// 校验传输对象。
    /// </summary>
    /// <typeparam name="TDto">
    /// 传输对象类型。
    /// </typeparam>
    /// <param name="dto">
    /// 待校验对象。
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// 对象为空或未通过校验。
    /// </exception>
    public static void EnsureValid<TDto>(TDto? dto)
    {
        if (dto is null)
            throw new InvalidOperationException("ui.text.submitteddatacannotbeempty.required");
        var validator = Validators.GetOrAdd(typeof(TDto), CreateValidator);
        var result = validator.Validate(new ValidationContext<TDto>(dto));
        if (result.IsValid)
            return;
        var message = string.Join("；", result.Errors.Select(x => x.ErrorMessage).Distinct());
        throw new InvalidOperationException(message);
    }

    /// <summary>
    /// 按运行时类型校验传输对象。
    /// </summary>
    /// <param name="dtoType">
    /// 传输对象类型。
    /// </param>
    /// <param name="dto">
    /// 待校验对象。
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// 对象为空或未通过校验。
    /// </exception>
    public static void EnsureValid(Type dtoType, object? dto)
    {
        ArgumentNullException.ThrowIfNull(dtoType);
        if (dto is null)
            throw new InvalidOperationException("ui.text.submitteddatacannotbeempty.required");
        var validator = Validators.GetOrAdd(dtoType, CreateValidator);
        var context = (IValidationContext)Activator.CreateInstance(typeof(ValidationContext<>).MakeGenericType(dtoType), dto)!;
        var result = validator.Validate(context);
        if (result.IsValid)
            return;
        var message = string.Join("；", result.Errors.Select(x => x.ErrorMessage).Distinct());
        throw new InvalidOperationException(message);
    }

    /// <summary>
    /// 把实体映射为传输对象后校验。
    /// </summary>
    /// <typeparam name="TDto">
    /// 新增、更新或导入传输对象类型。
    /// </typeparam>
    /// <param name="entity">
    /// 待写入实体。
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// 实体为空或未通过校验。
    /// </exception>
    public static void EnsureEntityValid<TDto>(object? entity)
    {
        if (entity is null)
            throw new InvalidOperationException("ui.text.submitteddatacannotbeempty.required");
        EnsureValid(entity.Adapt<TDto>());
    }

    /// <summary>
    /// 创建指定传输对象的验证器。
    /// </summary>
    /// <param name="dtoType">
    /// 传输对象类型。
    /// </param>
    /// <returns>
    /// 验证器。
    /// </returns>
    private static IValidator CreateValidator(Type dtoType)
    {
        if (!ValidatorTypes.Value.TryGetValue(dtoType, out var validatorType))
            throw new InvalidOperationException("ui.text.validatorisnotconfigured.message" + dtoType.Name);
        return (IValidator)Activator.CreateInstance(validatorType)!;
    }

    /// <summary>
    /// 扫描服务程序集中的验证器。
    /// </summary>
    /// <returns>
    /// 传输对象类型到验证器类型的对照。
    /// </returns>
    private static Dictionary<Type, Type> LoadValidatorTypes()
    {
        var map = new Dictionary<Type, Type>();
        foreach (var type in typeof(TaktDtoValidator).Assembly.GetTypes())
        {
            if (type.IsAbstract || !typeof(IValidator).IsAssignableFrom(type))
                continue;
            var current = type.BaseType;
            while (current is not null)
            {
                if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(AbstractValidator<>))
                {
                    map[current.GetGenericArguments()[0]] = type;
                    break;
                }
                current = current.BaseType;
            }
        }
        return map;
    }
}
