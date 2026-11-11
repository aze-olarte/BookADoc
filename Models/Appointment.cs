namespace BookADoc.Api.Models;

public class Appointment
{
  public int Id {get;set;}
  public string? Reason{get;set;}
  public string? Notes{get;set;}
  public DateTime BookedAt{get;set;} = DateTime.UtcNow;

  public int PatientProfileId{get;set;}
  public int AvailabilitySlotId{get;set;}

  public AppointmentStatus Status{get;set;} = AppointmentStatus.Pending;

  public PatientProfile PatientProfile{get;set;}=null!;
  public AvailabilitySlot AvailabilitySlot{get;set;}=null!;
}