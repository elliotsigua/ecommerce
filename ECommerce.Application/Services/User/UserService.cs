using AutoMapper;
using ECommerce.Application.ServiceInterfaces;
using ECommerce.Core.Settings;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Infrastructure.Utilities;
using ECommerce.Model.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.Application.Services;

public class UserService(
    IWorkContext workContext,
    IMapper mapper,
    IOptions<JwtSettings> jwtSettings,
    IRepository<User> userRepository,
    UserManager<User> userManager,
    RoleManager<Role> roleManager,
    SignInManager<User> signInManager) : IUserService
{
    private readonly IWorkContext _workContext = workContext;
    private readonly IMapper _mapper = mapper;
    private readonly IOptions<JwtSettings> _jwtSettings = jwtSettings;
    private readonly IRepository<User> _userRepository = userRepository;
    private readonly UserManager<User> _userManager = userManager;
    private readonly RoleManager<Role> _roleManager = roleManager;
    private readonly SignInManager<User> _signInManager = signInManager;

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var response = new AuthResponseDto { Success = false };

        var existingUser = await _userManager.FindByEmailAsync(request.Email!);
        if (existingUser is not null)
        {
            response.Errors = ["A user with this email already exists."];
            return response;
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.Email,
            IsActive = true,
        };

        var authResult = await _userManager.CreateAsync(user, request.Password!);
        if (!authResult.Succeeded)
        {
            response.Errors = authResult.Errors.Select(e => e.Description);
            return response;
        }

        var addResult = await _userRepository.AddAsync(user);
        if (addResult.Length < 0)
        {
            response.Errors = ["Adding user to database caused an error."];
            return response;
        }

        // Assign default role
        await _userManager.AddToRoleAsync(user, "User");

        var token = await GenerateJwtTokenAsync(user);
        var dto = _mapper.Map<User, UserDto>(user);

        _workContext.SetCurrentUser(user);

        return new()
        {
            Success = true,
            Message = "Registration successful.",
            Token = token,
            User = dto
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var response = new AuthResponseDto { Success = false };

        var user = await _userManager.FindByEmailAsync(request.Email!);
        if (user is null || !user.IsActive)
        {
            response.Errors = ["Invalid credentials."];
            return response;
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            request.Password!,
            isPersistent: request.RememberMe,
            lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            response.Errors = ["Account is locked. Please try again later."];
            return response;
        }

        if (result.IsNotAllowed)
        {
            response.Errors = ["Login is not allowed. Please verify your email."];
            return response;
        }

        if (!result.Succeeded)
        {
            response.Errors = ["Invalid credentials."];
            return response;
        }

        // TODO: Add LastLoginAt
        await _userManager.UpdateAsync(user);


        var token = await GenerateJwtTokenAsync(user);
        var dto = _mapper.Map<User, UserDto>(user);

        return new()
        {
            Success = true,
            Message = "Login successful.",
            Token = token,
            User = dto
        };
    }

    public async Task<AuthResponseDto> LogoutAsync()
    {
        await _signInManager.SignOutAsync();

        return new()
        {
            Success = true,
            Message = "Logged out successfully.",
        };
    }

    public async Task<AuthResponseDto> ChangePasswordAsync(long userId, ChangePasswordRequestDto request)
    {
        var response = new AuthResponseDto { Success = false };

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            response.Errors = ["User not found."];
            return response;
        }

        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword!,
            request.NewPassword!);
        if (!result.Succeeded)
        {
            response.Errors = result.Errors.Select(e => e.Description);
            return response;
        }

        return new()
        {
            Success = true,
            Message = "Password changed successfully.",
        };
    }

    public async Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email!);

        // Always return success to prevent email enumeration
        if (user is null || !await _userManager.IsEmailConfirmedAsync(user))
        {
            return new()
            {
                Success = true,
                Message = "If the email is registered you will receive a reset link."
            };
        }

        // TODO: Send email with the reset link containing: ?email={email}&token={Uri.EscapeDataString(token)}
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        return new()
        {
            Success = true,
            Message = "If the email is registered you will receive a reset link."
        };
    }

    public async Task<UserDto?> GetCurrentUserDtoAsync(long userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : _mapper.Map<User, UserDto>(user);
    }

    public async Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordRequestDto request)
    {
        var response = new AuthResponseDto { Success = false };
        var user = await _userManager.FindByEmailAsync(request.Email!);
        if (user is null)
        {
            response.Errors = ["Invalid request."];
            return response;
        }

        var result = await _userManager.ResetPasswordAsync(
            user,
            request.Token!,
            request.NewPassword!);
        if (!result.Succeeded)
        {
            response.Errors = result.Errors.Select(e => e.Description);
            return response;
        }

        return new()
        {
            Success = true,
            Message = "Password has been reset successfully."
        };
    }

    private async Task<string> GenerateJwtTokenAsync(User user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var secret = _jwtSettings.Value.Secret ?? throw new InvalidOperationException("JWT secret not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = DateTime.UtcNow.AddMinutes(_jwtSettings.Value.ExpiryMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Value.Issuer,
            audience: _jwtSettings.Value.Audience,
            claims: claims,
            expires: expiry,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
