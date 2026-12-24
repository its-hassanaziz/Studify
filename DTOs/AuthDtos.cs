using System.ComponentModel.DataAnnotations;
using Studify.Common.Validation;

namespace Studify.DTOs;

public class RegisterRequest : IValidatableObject
{
    [Display(Name = "Full Name")]
    [Required(ErrorMessage = "Full Name is required."), MaxLength(100, ErrorMessage = "Full Name cannot exceed 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Email Address")]
    [Required(ErrorMessage = "Email Address is required."), EmailAddress(ErrorMessage = "Enter a valid email address."), MaxLength(150, ErrorMessage = "Email Address cannot exceed 150 characters.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Password")]
    [Required(ErrorMessage = "Password is required.")]
    [StrongPassword]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Confirm Password")]
    [Required(ErrorMessage = "Please confirm your password."), Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? CurrentDegreeLevel { get; set; }

    [MaxLength(150)]
    public string? FieldOfStudy { get; set; }

    public bool ReceiveNewScholarshipAlerts { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var trimmedEmail = Email?.Trim();
        if (!string.IsNullOrWhiteSpace(trimmedEmail) && !string.IsNullOrEmpty(Password))
        {
            if (Password.Contains(trimmedEmail, StringComparison.OrdinalIgnoreCase))
            {
                yield return new ValidationResult(
                    "Password cannot contain your email address.",
                    new[] { nameof(Password) });
            }
        }
    }
}

public class LoginRequest : IValidatableObject
{
    [Display(Name = "Email Address")]
    [Required(ErrorMessage = "Email Address is required."), EmailAddress(ErrorMessage = "Enter a valid email address."), MaxLength(150, ErrorMessage = "Email Address cannot exceed 150 characters.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Password")]
    [Required(ErrorMessage = "Password is required.")]
    [MinLength(PasswordPolicy.LoginMinLength, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(PasswordPolicy.MaxLength, ErrorMessage = "Password cannot exceed 100 characters.")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(Password) && string.IsNullOrWhiteSpace(Password))
        {
            yield return new ValidationResult(
                "Password cannot be blank or spaces only.",
                new[] { nameof(Password) });
        }
    }
}

public class ChangePasswordRequest : IValidatableObject
{
    [Display(Name = "Current Password")]
    [Required(ErrorMessage = "Current Password is required.")]
    [MinLength(PasswordPolicy.LoginMinLength, ErrorMessage = "Current Password must be at least 6 characters.")]
    [MaxLength(PasswordPolicy.MaxLength)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Display(Name = "New Password")]
    [Required(ErrorMessage = "New Password is required.")]
    [StrongPassword]
    public string NewPassword { get; set; } = string.Empty;

    [Display(Name = "Confirm New Password")]
    [Required(ErrorMessage = "Please confirm your new password."), Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(CurrentPassword) &&
            !string.IsNullOrEmpty(NewPassword) &&
            string.Equals(CurrentPassword, NewPassword, StringComparison.Ordinal))
        {
            yield return new ValidationResult(
                "New password must be different from your current password.",
                new[] { nameof(NewPassword) });
        }
    }
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}

public class AuthApiCallResult
{
    public bool Ok { get; set; }
    public int Status { get; set; }
    public string? Role { get; set; }
    public string? Message { get; set; }
    public bool NeedsEmailVerification { get; set; }
    public bool AlreadyVerified { get; set; }
    public string? Email { get; set; }
}

public class FirebaseClientConfigDto
{
    public string ApiKey { get; set; } = string.Empty;
    public string AuthDomain { get; set; } = string.Empty;
    public string ProjectId { get; set; } = string.Empty;
    public string AppId { get; set; } = string.Empty;
}

public class FirebaseSignInRequest
{
    [Required(ErrorMessage = "Firebase ID token is required.")]
    public string IdToken { get; set; } = string.Empty;

    public bool RememberMe { get; set; }

    [MaxLength(100)]
    public string? FullName { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? CurrentDegreeLevel { get; set; }

    [MaxLength(150)]
    public string? FieldOfStudy { get; set; }

    public bool? ReceiveNewScholarshipAlerts { get; set; }
}

public class FirebaseRegisterProfileRequest
{
    [Required(ErrorMessage = "Firebase ID token is required.")]
    public string IdToken { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? FullName { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? CurrentDegreeLevel { get; set; }

    [MaxLength(150)]
    public string? FieldOfStudy { get; set; }

    public bool ReceiveNewScholarshipAlerts { get; set; } = true;
}

public class ForgotPasswordRequest
{
    [Display(Name = "Email Address")]
    [Required(ErrorMessage = "Email Address is required."), EmailAddress(ErrorMessage = "Enter a valid email address."), MaxLength(150)]
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    [Display(Name = "Email Address")]
    [Required(ErrorMessage = "Email Address is required."), EmailAddress(ErrorMessage = "Enter a valid email address."), MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Reset token is missing.")]
    public string Token { get; set; } = string.Empty;

    [Display(Name = "New Password")]
    [Required(ErrorMessage = "New Password is required.")]
    [StrongPassword]
    public string NewPassword { get; set; } = string.Empty;

    [Display(Name = "Confirm New Password")]
    [Required(ErrorMessage = "Please confirm your new password."), Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
