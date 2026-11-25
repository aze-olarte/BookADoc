using BookADoc.Api.DTOs.Auth;
using BookADoc.Api.Services;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using BookADoc.Api.Models;
using BookADoc.Api.Extensions;
using Bookadoc.Api.DTOs.Auth;

namespace BookADoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
  private const string RefreshCookie = "refresh_token";
  private readonly AuthService _authService;
  public AuthController(AuthService authService)
  {
    _authService = authService;
  }

  [HttpPost("register")]
  public async Task<IActionResult> Register(
    [FromBody]RegisterDto dto,
    [FromServices] IValidator<RegisterDto> validator)
  {
    var validationResult = await validator.ValidateAsync(dto);
    if(!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

    var result = await _authService.Register(dto);
    if(result == null) throw new ConflictException("Email is already in use.");
    return RespondWithSession(result);
  }

  [HttpPost("login")]
  public async Task<IActionResult> Login(
    [FromBody]LoginDto dto,
    [FromServices] IValidator<LoginDto> validator
  )
  {
    var validationResult = await validator.ValidateAsync(dto);
    if(!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

    var result = await _authService.Login(dto);
    if(result == null) throw new UnauthorizedException("Invalid email or password.");
    return RespondWithSession(result);
  }

  [HttpPost("refresh")]
  public async Task<IActionResult> Refresh()
  {
    var raw = Request.Cookies[RefreshCookie];
    if(string.IsNullOrEmpty(raw)) return Unauthorized();

    var result = await _authService.Refresh(raw);
    if(result == null)
    {
      ClearRefreshCookie();
      return Unauthorized();
    }
    return RespondWithSession(result);
  }

  [HttpPost("logout")]
  public async Task<IActionResult> Logout()
  {
    var raw = Request.Cookies[RefreshCookie];
    if(!string.IsNullOrEmpty(raw)) await _authService.Logout(raw);
    ClearRefreshCookie();
    return NoContent();
  }

  [HttpGet("me")]
  [Authorize]
  public async Task<IActionResult> Me(
  )
  {
    var userId = User.GetUserId();
    var user = await _authService.GetCurrentUser(userId);
    if(user == null) return NotFound();
    return Ok(user);
  }

  private IActionResult RespondWithSession(AuthResult result)
  {
    Response.Cookies.Append(RefreshCookie, result.RefreshToken, new CookieOptions
    {
      HttpOnly = true,
      Secure = true,
      SameSite = SameSiteMode.Lax,
      Expires = result.RefreshExpiresAt,
      Path = "/api/auth"
    });
    return Ok(result.Response);
  }

  private void ClearRefreshCookie()
  {
    Response.Cookies.Delete(RefreshCookie, new CookieOptions
    {
      Path = "/api/auth"
    });
  }
}