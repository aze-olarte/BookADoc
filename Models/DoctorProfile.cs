namespace BookADoc.Api.Models;

public class DoctorProfile
{
  public int Id {get;set;}
  public string LicenseNumber{get;set;}=string.Empty;
  public string? Bio{get;set;}
  public decimal ConsultationFee {get;set;}

  public int UserId{get;set;}

  public User User {get;set;} = null!;

  public int SpecializationId {get;set;}
  public Specialization Specialization{get;set;} = null!;

  public ICollection<AvailabilitySlot> AvailabilitySlots{get;set;} = new List<AvailabilitySlot>();
}