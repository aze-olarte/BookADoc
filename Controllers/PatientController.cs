using BookADoc.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookADoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class PatientController : ControllerBase
{
  private readonly PatientService _patientService;

  public PatientController(PatientService patientService)
  {
    _patientService = patientService;
  }

  [HttpGet()]
  [Authorize(Policy = "AdminOnly")]
  public async Task<IActionResult> GetAll()
  {
    var result = await _patientService.GetPatients();
    return Ok(result);
  }
}
