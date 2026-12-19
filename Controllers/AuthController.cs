using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Studify.Common.Exceptions;
using Studify.Common.Extensions;
using Studify.Common.Settings;
using Studify.DTOs;
using Studify.Services.Interfaces;

namespace Studify.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("AuthPolicy")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;
    private readonly INotificationSignal _signal;
    private readonly FirebaseSettings _firebaseSettings;

    public AuthController(
        IAuthService authService,
        IUserService userService,
        ITokenService tokenService,
        INotificationSignal signal,
        IOptions<FirebaseSettings> firebaseSettings)
    {
        _authService = authService;
        _userService = userService;
        _tokenService = tokenService;
        _signal = signal;
        _firebaseSettings = firebaseSettings.Value;
    }

    [HttpGet("firebase-config")]
    public ActionResult<FirebaseClientConfigDto> GetFirebaseConfig()
    {
        return Ok(new FirebaseClientConfigDto
        {
            ApiKey = _firebaseSettings.ApiKey,
            AuthDomain = _firebaseSettings.AuthDomain,
            ProjectId = _firebaseSettings.ProjectId,
            AppId = _firebaseSettings.AppId
        });
    }

    [HttpPost("firebase")]
    public async Task<ActionResult<AuthResponse>> FirebaseSignIn(
        [FromBody] FirebaseSignInRequest request,
        CancellationToken ct)
    {
        var (user, shouldScanAlerts) = await _authService.AuthenticateWithFirebaseAsync(request, ct);
        await SignInCookieAsync(user, request.RememberMe);

        if (shouldScanAlerts)
        {
            _signal.RequestAlertScan();
        }

        var response = await _authService.CreateAuthResponseAsync(user);
        return Ok(response);
    }

    [HttpPost("firebase-register-profile")]
    public async Task<ActionResult<MessageResponse>> RegisterFirebaseProfile(
        [FromBody] FirebaseRegisterProfileRequest request,
        CancellationToken ct)
    {
        await _authService.RegisterFirebaseProfileAsync(request, ct);
        return Ok(new MessageResponse("Verification email sent. Please verify your email address before signing in."));
    }

    [HttpPost("register")]
    public ActionResult<AuthResponse> RegisterDisabled() =>
        throw new BadRequestException("Direct registration is disabled. Please sign up via Firebase authentication.");

    [HttpPost("login")]
    public ActionResult<AuthResponse> LoginDisabled() =>
        throw new BadRequestException("Direct password login is disabled. Please sign in via Firebase authentication.");

    [HttpPost("forgot-password")]
    public ActionResult<MessageResponse> ForgotPasswordDisabled() =>
        throw new BadRequestException("Password recovery is managed by Firebase authentication.");

    [HttpPost("reset-password")]
    public ActionResult<MessageResponse> ResetPasswordDisabled() =>
        throw new BadRequestException("Password reset is managed by Firebase authentication.");

    [Authorize]
    [HttpPut("change-password")]
    public ActionResult<MessageResponse> ChangePasswordDisabled() =>
        throw new BadRequestException("Password updates are managed by Firebase authentication.");

    [HttpPost("logout")]
    public async Task<ActionResult<MessageResponse>> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new MessageResponse("Signed out successfully."));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me(CancellationToken ct)
    {
        var userDto = await _userService.GetByIdAsync(User.GetUserId(), ct);
        return Ok(userDto);
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ActionResult<UserDto>> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var updated = await _userService.UpdateProfileAsync(User.GetUserId(), request, ct);
        return Ok(updated);
    }

    private async Task SignInCookieAsync(Models.User user, bool isPersistent)
    {
        var principal = _tokenService.CreatePrincipal(user, CookieAuthenticationDefaults.AuthenticationScheme);
        var props = new AuthenticationProperties
        {
            IsPersistent = isPersistent,
            ExpiresUtc = isPersistent ? DateTimeOffset.UtcNow.AddDays(14) : DateTimeOffset.UtcNow.AddHours(8)
        };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);
    }
}
