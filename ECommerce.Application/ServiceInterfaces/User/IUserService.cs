using ECommerce.Model.Dto;

namespace ECommerce.Application.ServiceInterfaces;

public interface IUserService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<AuthResponseDto> LogoutAsync();
    Task<AuthResponseDto> ChangePasswordAsync(long userId, ChangePasswordRequestDto request);
    Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto request);
    Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordRequestDto request);
    Task<UserDto?> GetCurrentUserDtoAsync(long userId);
}
