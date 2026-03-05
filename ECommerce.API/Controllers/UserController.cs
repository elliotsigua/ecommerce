using ECommerce.Application.ServiceInterfaces;
using ECommerce.Infrastructure.Utilities;
using ECommerce.Model.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class UserController(
    IWorkContext workContext,
    IUserService userContext,
    ILogger<UserController> logger) : ControllerBase
{
    private readonly IWorkContext _workContext = workContext;
    private readonly IUserService _userService = userContext;
    private readonly ILogger<UserController> _logger = logger;

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _userService.RegisterAsync(request);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _userService.LoginAsync(request);
        return response.Success ? Ok(response) : Unauthorized(response);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var response = await _userService.LogoutAsync();
        return Ok(response);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        if (_workContext.User is null)
            return Unauthorized();

        var dto = await _userService.GetCurrentUserDtoAsync(_workContext.User!.Id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (_workContext.User is null)
            return Unauthorized();

        var response = await _userService.ChangePasswordAsync(_workContext.User!.Id, request);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _userService.ForgotPasswordAsync(request);
        return Ok(response); // Always 200 to prevent enumeration
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _userService.ResetPasswordAsync(request);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}
