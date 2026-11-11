namespace BookADoc.Api.Models;

public class User
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string PasswordHash { get; set; } = string.Empty;
  public Role Role { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  public DoctorProfile? DoctorProfile { get; set; }
  public PatientProfile? PatientProfile { get; set; }
}

