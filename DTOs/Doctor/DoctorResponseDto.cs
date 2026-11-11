namespace BookADoc.Api.DTOs.Doctor;

public class DoctorResponseDto : DoctorSummaryDto
{
  public string Email { get; set; } = string.Empty;
  public string LicenseNumber { get; set; } = string.Empty;

}