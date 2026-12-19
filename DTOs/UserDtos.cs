using System.ComponentModel.DataAnnotations;

namespace Studify.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string AuthProvider { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Country { get; set; }
    public string? CurrentDegreeLevel { get; set; }
    public string? FieldOfStudy { get; set; }
    public bool IsActive { get; set; }
    public bool ReceiveNewScholarshipAlerts { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateProfileRequest
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? CurrentDegreeLevel { get; set; }

    [MaxLength(150)]
    public string? FieldOfStudy { get; set; }

    public bool ReceiveNewScholarshipAlerts { get; set; } = true;
}

// Admin: change a user's role ("Admin" or "Student")
public class ChangeRoleRequest
{
    [Required]
    public string Role { get; set; } = string.Empty;
}

// Admin: activate / deactivate a user account
public class ChangeUserStatusRequest
{
    public bool IsActive { get; set; }
}

// Query string parameters for the admin users list: /api/admin/users?search=john&role=Student&page=1
public class UserQueryParameters
{
    public string? Search { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
