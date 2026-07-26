using System.ComponentModel.DataAnnotations;

namespace Inovar_Assessment.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public class EnumValueAttribute<TEnum> : ValidationAttribute
    where TEnum : struct, Enum
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is TEnum enumValue && Enum.IsDefined(enumValue))
        {
            return ValidationResult.Success;
        }

        var allowed = string.Join(", ", Enum.GetNames<TEnum>());
        var memberNames = context.MemberName is not null
            ? new[] { context.MemberName }
            : null;

        return new ValidationResult(
            $"'{value}' is not a valid {typeof(TEnum).Name}. Allowed values: {allowed}.",
            memberNames);
    }
}
