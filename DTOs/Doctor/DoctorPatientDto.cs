public class DoctorPatientDto
{
  public int PatientProfileId {get; set;}
  public string Name {get; set;} = string.Empty;
  public string Email { get; set; } = string.Empty;
  public int TotalAppointments {get; set;}
  public DateOnly LastAppointmentDate {get; set;}
}