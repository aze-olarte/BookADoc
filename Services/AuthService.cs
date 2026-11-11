using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BookADoc.Api.Data;
using BookADoc.Api.DTOs;
using BookADoc.Api.DTOs.Auth;
using BookADoc.Api.DTOs.Specialization;
using BookADoc.Api.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

namespace BookADoc.Api.Services;

public class AuthService
{
  private readonly AppDbContext _context;
  private readonly IConfiguration _configuration;

  public AuthService(AppDbContext context, IConfiguration configuration)
  {
    _configuration = configuration;
    _context = context;
  }

  private string GenerateToken(User user)
  {
    var secret = _configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret is not configured.");
    var expiryHours = _configuration["Jwt:ExpiryHours"] ?? throw new InvalidOperationException("Jwt:ExpiryHours is not configured");

    var claims = new List<Claim>
    {
      new(ClaimTypes.NameIdentifier, user.Id.ToString()),
      new(ClaimTypes.Email, user.Email),
      new(ClaimTypes.Role, user.Role.ToString())
    };

    if (user.DoctorProfile != null)
      claims.Add(new Claim("doctorProfileId", user.DoctorProfile.Id.ToString()));
    if (user.PatientProfile != null)
      claims.Add(new Claim("patientProfileId", user.PatientProfile.Id.ToString()));

    var tokenDescriptor = new SecurityTokenDescriptor
    {
      Subject = new ClaimsIdentity(claims),
      Expires = DateTime.UtcNow.AddHours(int.Parse(expiryHours)),
      Issuer = _configuration["Jwt:Issuer"],        // needed once ValidateIssuer = true
      Audience = _configuration["Jwt:Audience"],    // needed once ValidateAudience = true
      SigningCredentials = new SigningCredentials(
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
        SecurityAlgorithms.HmacSha256Signature)
    };

    var handler = new JwtSecurityTokenHandler();
    return handler.WriteToken(handler.CreateToken(tokenDescriptor));
  }

  // One place builds the response, so Register and Login always match
  private AuthResponseDto BuildResponse(User user) => new()
  {
    Id = user.Id,
    Token = GenerateToken(user),
    Name = user.Name,
    Email = user.Email,
    Role = user.Role.ToString(),
    DoctorProfileId = user.DoctorProfile?.Id,
    PatientProfileId = user.PatientProfile?.Id
  };

  public async Task<AuthResponseDto?> Register(RegisterDto dto)
  {
    var email = dto.Email.Trim().ToLowerInvariant();

    if (await _context.Users.AnyAsync(u => u.Email == email))
      return null;                                   // duplicate email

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

    _context.Users.Add(user);                         // the profile is saved with it, in one transaction

    try
    {
      await _context.SaveChangesAsync();
    }
    catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
    {
      return null;                                    // lost a race on email (or license number)
    }

    return BuildResponse(user);
  }

  public async Task<AuthResponseDto?> Login(LoginDto dto)
  {
    var email = dto.Email.Trim().ToLowerInvariant();

    var user = await _context.Users
      .AsNoTracking()
      .Include(u => u.DoctorProfile)
      .Include(u => u.PatientProfile)
      .FirstOrDefaultAsync(u => u.Email == email);

    if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
      return null;

    return BuildResponse(user);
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