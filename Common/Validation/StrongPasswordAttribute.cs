using System.ComponentModel.DataAnnotations;

namespace Studify.Common.Validation;

public static class PasswordPolicy
{
    public const int MinLength = 8;
    public const int LoginMinLength = 6;
    public const int MaxLength = 100;

    public static bool HasMinLength(string? password) =>
        !string.IsNullOrEmpty(password) && password.Length >= MinLength;

    public static bool HasUppercase(string? password) =>
        !string.IsNullOrEmpty(password) && password.Any(char.IsUpper);

    public static bool HasLowercase(string? password) =>
        !string.IsNullOrEmpty(password) && password.Any(char.IsLower);

    public static bool HasDigit(string? password) =>
        !string.IsNullOrEmpty(password) && password.Any(char.IsDigit);

    public static bool HasSpecialChar(string? password) =>
        !string.IsNullOrEmpty(password) && password.Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));

    public static bool HasNoSpaces(string? password) =>
        string.IsNullOrEmpty(password) || !password.Any(char.IsWhiteSpace);

    public static int GetMetRuleCount(string? password)
    {
        if (string.IsNullOrEmpty(password)) return 0;

        var count = 0;
        if (HasMinLength(password)) count++;
        if (HasUppercase(password)) count++;
        if (HasLowercase(password)) count++;
        if (HasDigit(password)) count++;
        if (HasSpecialChar(password)) count++;
        if (HasNoSpaces(password)) count++;
        return count;
    }

    public static string? ValidateStrongPassword(string? password, string displayName = "Password")
    {
        if (string.IsNullOrEmpty(password))
        {
            return $"{displayName} is required.";
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return $"{displayName} cannot be blank or spaces only.";
        }

        if (!HasNoSpaces(password))
        {
            return $"{displayName} cannot contain spaces.";
        }

        if (password.Length > MaxLength)
        {
            return $"{displayName} cannot exceed {MaxLength} characters.";
        }

        var missing = new List<string>();
        if (!HasMinLength(password)) missing.Add($"at least {MinLength} characters");
        if (!HasUppercase(password)) missing.Add("an uppercase letter (A-Z)");
        if (!HasLowercase(password)) missing.Add("a lowercase letter (a-z)");
        if (!HasDigit(password)) missing.Add("a number (0-9)");
        if (!HasSpecialChar(password)) missing.Add("a special character (!@#$%^&*)");

        if (missing.Count == 0)
        {
            return null;
        }

        if (missing.Count == 1)
        {
            return $"{displayName} must contain {missing[0]}.";
        }

        var joined = string.Join(", ", missing.Take(missing.Count - 1)) + " and " + missing[^1];
        return $"{displayName} must contain {joined}.";
    }
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class StrongPasswordAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var password = value as string;

        // Let [Required] report empty/null values so users don't get duplicate required errors.
        if (string.IsNullOrEmpty(password))
        {
            return ValidationResult.Success;
        }

        var displayName = string.IsNullOrWhiteSpace(validationContext.DisplayName)
            ? "Password"
            : validationContext.DisplayName;

        var error = PasswordPolicy.ValidateStrongPassword(password, displayName);
        if (error is null)
        {
            return ValidationResult.Success;
        }

        var members = string.IsNullOrEmpty(validationContext.MemberName)
            ? null
            : new[] { validationContext.MemberName };

        return new ValidationResult(error, members);
    }
}
