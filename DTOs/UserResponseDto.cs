using BookADoc.Api.DTOs.Specialization;
namespace BookADoc.Api.DTOs;

public class UserResponseDto
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Role { get; set; } = string.Empty;
  public string? LicenseNumber { get; set; }
  public decimal? ConsultationFee { get; set; }
  public string? Bio { get; set; }
  public SpecializationResponseDto? Specialization { get; set; }

  public DateTime CreatedAt { get; set; }
  public int? DoctorProfileId { get; set; }
  public int? PatientProfileId { get; set; }
}