using System.Security.Claims;

namespace BookADoc.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
  public static int GetUserId(this ClaimsPrincipal user) =>
    int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

  public static int? GetDoctorProfileId(this ClaimsPrincipal user) =>
    int.TryParse(user.FindFirstValue("doctorProfileId"), out var id) ? id : null;

  public static int? GetPatientProfileId(this ClaimsPrincipal user) =>
    int.TryParse(user.FindFirstValue("patientProfileId"), out var id) ? id : null;
}