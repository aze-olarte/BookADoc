using System.Text.Json.Serialization;
using BookADoc.Api.Models;
namespace BookADoc.Api.DTOs.Auth;

public class RegisterDto
{
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Password { get; set; } = string.Empty;

  public Role Role { get; set; }

  // Doctor-only 
  public string? LicenseNumber { get; set; }
  public int? SpecializationId { get; set; }
  public decimal? ConsultationFee { get; set; }
  public string? Bio { get; set; }

}