using BookADoc.Api.Models;
using BookADoc.Api.DTOs.Auth;
using BookADoc.Api.Data;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using BookADoc.Api.DTOs;
using BookADoc.Api.DTOs.Specialization;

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

  private string GenerateToken(User user, DoctorProfile? doctorProfile = null)
  {
    var secret = _configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret is not configured.");
    var expiryHours = _configuration["Jwt:ExpiryHours"] ?? throw new InvalidOperationException("Jwt:ExpiryHours is not configured");
    var key = Encoding.UTF8.GetBytes(secret);

    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role.ToString())
    };

    if (doctorProfile != null)
    {
      claims.Add(new Claim("doctorProfileId", doctorProfile.Id.ToString()));
    }

    var tokenDescriptor = new SecurityTokenDescriptor
    {
      Subject = new ClaimsIdentity(claims),
      Expires = DateTime.UtcNow.AddHours(int.Parse(expiryHours)),
      SigningCredentials = new SigningCredentials(
        new SymmetricSecurityKey(key),
        SecurityAlgorithms.HmacSha256Signature
      )
    };

    var tokenHandler = new JwtSecurityTokenHandler();
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
  }

  public async Task<AuthResponseDto?> Register(RegisterDto dto)
  {

    var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());
    if (existingUser != null)
    {
      return null;
    }

    var user = new User
    {
      Name = dto.Name,
      Email = dto.Email,
      Role = dto.Role,
      PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
    };

    _context.Users.Add(user);
    await _context.SaveChangesAsync();

    var token = "";

    if (user.Role.ToString() == "Doctor")
    {
      var doctorProfile = new DoctorProfile
      {
        UserId = user.Id,
        LicenseNumber = dto.LicenseNumber ?? string.Empty,
        ConsultationFee = dto.ConsultationFee ?? 0,
        SpecializationId = dto.SpecializationId ?? 0
      };

      _context.DoctorProfiles.Add(doctorProfile);
      await _context.SaveChangesAsync();
      token = GenerateToken(user, doctorProfile);
    }
    else
    {
      token = GenerateToken(user);
    }

    return new AuthResponseDto
    {
      Token = token,
      Name = user.Name,
      Email = user.Email,
      Role = user.Role.ToString()
    };
  }

  public async Task<AuthResponseDto?> Login(LoginDto dto)
  {
    var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

    if (existingUser == null) return null;

    var hashedPassword = existingUser.PasswordHash;
    var inputPassword = dto.Password;
    bool isVerified = BCrypt.Net.BCrypt.Verify(inputPassword, hashedPassword);

    if (!isVerified) return null;

    var token = "";
    var doctorProfileId = 0;

    if (existingUser.Role == Role.Doctor)
    {
      var doctorProfile = await _context.DoctorProfiles.FirstOrDefaultAsync(d => d.UserId == existingUser.Id);
      if (doctorProfile != null)
      {
        doctorProfileId = doctorProfile.Id;
      }
      token = GenerateToken(existingUser, doctorProfile);
    }
    else
    {
      token = GenerateToken(existingUser);
    }

    return new AuthResponseDto
    {
      Id = existingUser.Id,
      Token = token,
      Name = existingUser.Name,
      Email = existingUser.Email,
      Role = existingUser.Role.ToString(),
      DoctorProfileId = doctorProfileId
    };
  }

  public async Task<UserResponseDto?> GetCurrentUser(int userId)
  {
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
    if (user == null) return null;

    var userResponse = new UserResponseDto
    {
      Id = user.Id,
      Name = user.Name,
      Email = user.Email,
      Role = user.Role.ToString(),
      CreatedAt = user.CreatedAt
    };

    var doctorData = await _context.DoctorProfiles.Include(u => u.Specialization).FirstOrDefaultAsync(u => u.UserId == userId);
    if (doctorData != null)
    {
      userResponse.LicenseNumber = doctorData.LicenseNumber;
      userResponse.ConsultationFee = doctorData.ConsultationFee;
      userResponse.Bio = doctorData.Bio;
      userResponse.Specialization = new SpecializationResponseDto
      {
        Id = doctorData.Specialization.Id,
        Name = doctorData.Specialization.Name
      };
    }

    return userResponse;
  }
}

