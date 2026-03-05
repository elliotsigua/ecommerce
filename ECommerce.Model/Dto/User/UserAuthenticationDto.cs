using System.ComponentModel.DataAnnotations;

namespace ECommerce.Model.Dto;

public record RegisterRequestDto
{
    [Required, MaxLength(100)]
    public string? FirstName { get; set; }
    [Required, MaxLength(100)]
    public string? LastName { get; set; }
    [Required, EmailAddress]
    public string? Email { get; set; }
    [Required, MinLength(8)]
    public string? Password { get; set; }
    [Required, Compare(nameof(Password))]
    public string? ConfirmPassword { get; set; }
}

public class LoginRequestDto
{
    [Required, EmailAddress]
    public string? Email { get; set; }
    [Required]
    public string? Password { get; set; }
    public bool RememberMe { get; set; } = false;
}

public class ChangePasswordRequestDto
{
    [Required]
    public string? CurrentPassword { get; set; }
    [Required, MinLength(8)]
    public string? NewPassword { get; set; }
    [Required, Compare(nameof(NewPassword))]
    public string? ConfirmNewPassword { get; set; }
}

public class ForgotPasswordRequestDto
{
    [Required, EmailAddress]
    public string? Email { get; set; }
}

public record ResetPasswordRequestDto
{
    [Required, EmailAddress]
    public string? Email { get; set; }
    [Required]
    public string? Token { get; set; }
    [Required, MinLength(8)]
    public string? NewPassword { get; set; }
    [Required, Compare(nameof(NewPassword))]
    public string? ConfirmNewPassword { get; set; }
}

public record AuthResponseDto
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? Token { get; set; }
    public UserDto? User { get; set; }
    public IEnumerable<string>? Errors { get; set; }
}
