namespace BookADoc.Api.Models;

public class AvailabilitySlot
{
  public int Id {get;set;}
  public DateOnly Date{get;set;}
  public TimeOnly StartTime{get;set;}
  public TimeOnly EndTime{get;set;}

  public int DoctorProfileId{get;set;}
  public DoctorProfile DoctorProfile{get;set;}=null!;
  public ICollection<Appointment> Appointments{get;set;} = new List<Appointment>();
}