namespace BookADoc.Api.DTOs.AvailabilitySlot;

public class UpdateAvailabilitySlotDto
{
  public int Id {get;set;}
  public DateOnly Date {get;set;}
  public TimeOnly StartTime {get; set;}
  public TimeOnly EndTime {get;set;}
  public bool IsBooked{get;set;}
}