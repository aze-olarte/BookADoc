using BookADoc.Api.DTOs.Appointment;

namespace BookADoc.Api.DTOs.Report; 

public class AppointmentReportDto
{
  public int TotalAppointments {get;set;}
  public Dictionary<string, int> ByStatus {get;set;} = new();
  public List<SpecializationCountDto> BySpecialization {get;set;} = new();
  public List<AppointmentResponseDto> Appointments {get;set;} = new();

}

public class SpecializationCountDto
{
  public string Specialization {get;set;} = string.Empty;
  public int Count {get;set;}
}