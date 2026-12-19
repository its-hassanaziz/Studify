using System.ComponentModel.DataAnnotations;

namespace Studify.DTOs;

public class RegisterRequest
{
    [Display(Name = "Full Name")]
    [Required(ErrorMessage = "Full Name is required."), MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Email Address")]
    [Required(ErrorMessage = "Email Address is required."), EmailAddress(ErrorMessage = "Enter a valid email address."), MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Password")]
    [Required(ErrorMessage = "Password is required."), MinLength(6, ErrorMessage = "Password must be at least 6 characters."), MaxLength(100)]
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
}

public class LoginRequest
{
    [Display(Name = "Email Address")]
    [Required(ErrorMessage = "Email Address is required."), EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Password")]
    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public class ChangePasswordRequest
{
    [Display(Name = "Current Password")]
    [Required(ErrorMessage = "Current Password is required.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Display(Name = "New Password")]
    [Required(ErrorMessage = "New Password is required."), MinLength(6, ErrorMessage = "New Password must be at least 6 characters."), MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;

    [Display(Name = "Confirm New Password")]
    [Required(ErrorMessage = "Please confirm your new password."), Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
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
    [Required(ErrorMessage = "New Password is required."), MinLength(6, ErrorMessage = "New Password must be at least 6 characters."), MaxLength(100)]
    public string NewPassword { get; set; } = string.Empty;

    [Display(Name = "Confirm New Password")]
    [Required(ErrorMessage = "Please confirm your new password."), Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
