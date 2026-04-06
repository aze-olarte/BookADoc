namespace BookADoc.Api.DTOs.AvailabilitySlot;

public class CreateAvailabilitySlotDto
{
  public DateOnly Date {get;set;}
  public TimeOnly StartTime {get; set;}
  public TimeOnly EndTime {get;set;}
}