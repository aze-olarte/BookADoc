using Bookadoc.Api.DTOs.Auth;
using BookADoc.Api.Data;
using BookADoc.Api.DTOs;
using BookADoc.Api.DTOs.Auth;
using BookADoc.Api.DTOs.Specialization;
using BookADoc.Api.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BookADoc.Api.Services;

public class AuthService
{
  private readonly AppDbContext _context;
  private readonly IConfiguration _configuration;
  private readonly TokenService _tokens;

  public AuthService(AppDbContext context, IConfiguration configuration, TokenService tokens)
  {
    _configuration = configuration;
    _context = context;
    _tokens = tokens;
  }

  private AuthResponseDto BuildResponse(User user) => new()
  {
    Id = user.Id,
    Token = _tokens.CreateAccessToken(user),
    Name = user.Name,
    Email = user.Email,
    Role = user.Role.ToString(),
    DoctorProfileId = user.DoctorProfile?.Id,
    PatientProfileId = user.PatientProfile?.Id
  };

  private (string Raw, DateTime ExpiresAt) AddRefreshToken(int userId)
  {
    var raw = _tokens.CreateRefreshToken();
    var now = DateTime.UtcNow;
    var expiresAt = now.Add(_tokens.RefreshTokenLifetime);

    _context.RefreshTokens.Add(new RefreshToken
    {
      UserId = userId,
      TokenHash = TokenService.Hash(raw),
      CreatedAt = now,
      ExpiresAt = expiresAt
    });

    return (raw, expiresAt);
  }

  public async Task<AuthResult?> Register(RegisterDto dto)
  {
    var email = dto.Email.Trim().ToLowerInvariant();

    if (await _context.Users.AnyAsync(u => u.Email == email))
      return null;

    var user = new User
    {
      Name = dto.Name.Trim(),
      Email = email,
      Role = dto.Role,
      PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
      CreatedAt = DateTime.UtcNow
    };

    switch (dto.Role)
    {
      case Role.Doctor:
        if (!await _context.Specializations.AnyAsync(s => s.Id == dto.SpecializationId))
          throw new ValidationException("Specialization does not exist.");

        user.DoctorProfile = new DoctorProfile
        {
          LicenseNumber = dto.LicenseNumber!,
          ConsultationFee = dto.ConsultationFee!.Value,
          SpecializationId = dto.SpecializationId!.Value,
          Bio = dto.Bio
        };
        break;

      case Role.Patient:
        user.PatientProfile = new PatientProfile();
        break;

      default:
        throw new ValidationException("Role must be Patient or Doctor.");
    }

    _context.Users.Add(user);

    try
    {
      await _context.SaveChangesAsync();
    }
    catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
    {
      return null;          
    }

    var (raw, expiresAt) = AddRefreshToken(user.Id);
    await _context.SaveChangesAsync();

    return new AuthResult(BuildResponse(user), raw, expiresAt);
  }

  public async Task<AuthResult?> Login(LoginDto dto)
  {
    var email = dto.Email.Trim().ToLowerInvariant();

    var user = await _context.Users
      .AsNoTracking()
      .Include(u => u.DoctorProfile)
      .Include(u => u.PatientProfile)
      .FirstOrDefaultAsync(u => u.Email == email);

    if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
      return null;

    var (raw, expiresAt) = AddRefreshToken(user.Id);
    await _context.SaveChangesAsync();

    return new AuthResult(BuildResponse(user), raw, expiresAt);
  }

  public async Task<AuthResult?> Refresh(string rawToken)
  {
    var hash = TokenService.Hash(rawToken);

    var stored = await _context.RefreshTokens
      .Include(t => t.User).ThenInclude(u => u.DoctorProfile)
      .Include(t => t.User).ThenInclude(u => u.PatientProfile)
      .FirstOrDefaultAsync(t => t.TokenHash == hash);

    if (stored == null) return null;

    if (stored.RevokedAt != null)
    {
      await _context.RefreshTokens
        .Where(t => t.UserId == stored.UserId && t.RevokedAt == null)
        .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, DateTime.UtcNow));
      return null;
    }

    if(stored.ExpiresAt <= DateTime.UtcNow) return null;

    var (raw, expiresAt) = AddRefreshToken(stored.UserId);
    stored.RevokedAt = DateTime.UtcNow;
    stored.ReplacedByTokenHash = TokenService.Hash(raw);
    await _context.SaveChangesAsync();

    return new AuthResult(BuildResponse(stored.User), raw, expiresAt);
  }

  public async Task Logout(string rawToken)
  {
    var hash = TokenService.Hash(rawToken);

    var stored = await _context.RefreshTokens
      .FirstOrDefaultAsync(t => t.TokenHash == hash && t.RevokedAt == null);

    if(stored == null) return;

    stored.RevokedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync();
  }
  public async Task<UserResponseDto?> GetCurrentUser(int userId)
  {
    var user = await _context.Users
      .AsNoTracking()
      .Include(u => u.DoctorProfile).ThenInclude(d => d!.Specialization)
      .Include(u => u.PatientProfile)
      .FirstOrDefaultAsync(u => u.Id == userId);

    if (user == null) return null;

    var response = new UserResponseDto
    {
      Id = user.Id,
      Name = user.Name,
      Email = user.Email,
      Role = user.Role.ToString(),
      CreatedAt = user.CreatedAt,
      DoctorProfileId = user.DoctorProfile?.Id,
      PatientProfileId = user.PatientProfile?.Id
    };

    if (user.DoctorProfile is { } d)
    {
      response.LicenseNumber = d.LicenseNumber;
      response.ConsultationFee = d.ConsultationFee;
      response.Bio = d.Bio;
      response.Specialization = new SpecializationResponseDto
      {
        Id = d.Specialization.Id,
        Name = d.Specialization.Name
      };
    }

    return response;
  }
}