using BookADoc.Api.DTOs.Specialization;

namespace BookADoc.Api.DTOs.Doctor;

public class DoctorSummaryDto
{
  public int Id {get;set;}
  public string Name {get;set;} = string.Empty;
  public SpecializationResponseDto Specialization {get;set;} = null!;
}