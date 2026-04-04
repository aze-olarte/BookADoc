using BookADoc.Api.DTOs.Specialization;

namespace BookADoc.Api.DTOs.Doctor;

public class DoctorResponseDto
{
  public int Id {get;set;}
  public int UserId {get;set;}
  public string Name {get;set;} = string.Empty;
  public string Email {get;set;} = string.Empty;
  public string LicenseNumber{get;set;} = string.Empty;
  public decimal ConsultationFee{get;set;}
  public string? Bio {get;set;}
  public SpecializationResponseDto Specialization {get;set;} = null!;
}