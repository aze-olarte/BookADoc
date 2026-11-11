using BookADoc.Api.Models;

namespace BookADoc.Api.DTOs.Appointment;

public class AppointmentResponseDto
{
  public int Id { get; set; }
  public int SlotId { get; set; }
  public int PatientProfileId { get; set; }
  public int DoctorProfileId { get; set; }
  public string PatientName { get; set; } = string.Empty;
  public string DoctorName { get; set; } = string.Empty;
  public string Specialization { get; set; } = string.Empty;
  public DateOnly Date { get; set; }
  public TimeOnly StartTime { get; set; }
  public TimeOnly EndTime { get; set; }
  public AppointmentStatus Status { get; set; }
  public string? Reason { get; set; }
  public string? Notes { get; set; }
  public DateTime BookedAt { get; set; }

}