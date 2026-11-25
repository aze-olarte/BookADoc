using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BookADoc.Api.Models;
using Microsoft.IdentityModel.Tokens;

public class TokenService
{
  private readonly IConfiguration _configuration;
  public TokenService(IConfiguration configuration)
  {
    _configuration = configuration;
  }

  public TimeSpan RefreshTokenLifetime => TimeSpan.FromDays(
    int.Parse(_configuration["Jwt:RefreshTokenDays"]
      ?? throw new InvalidOperationException("Jwt:RefreshTokenDays is not configured")));
  public string CreateAccessToken(User user)
  {
    var secret = _configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret is not configured.");
    var minutes = _configuration["Jwt:AccessTokenMinutes"] ?? throw new InvalidOperationException("Jwt:AccessTokenMinutes is not configured");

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
      Expires = DateTime.UtcNow.AddMinutes(int.Parse(minutes)),
      Issuer = _configuration["Jwt:Issuer"],
      Audience = _configuration["Jwt:Audience"],
      SigningCredentials = new SigningCredentials(
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
        SecurityAlgorithms.HmacSha256Signature)
    };

    var handler = new JwtSecurityTokenHandler();
    return handler.WriteToken(handler.CreateToken(tokenDescriptor));
  }

  public string CreateRefreshToken()
  {
    return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
  }

  public static string Hash(string token)
  {
    return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
  }

}