using BookADoc.Api.DTOs.Auth;
using BookADoc.Api.Services;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using BookADoc.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BookADoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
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
    return Ok(result);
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
    return Ok(result);
  }

  [HttpGet("me")]
  [Authorize]
  public async Task<IActionResult> Me(
  )
  {
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var user = await _authService.GetCurrentUser(userId);
    if(user == null) return NotFound();
    return Ok(user);
  }
}