using BookADoc.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookADoc.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class DoctorController : ControllerBase
{
  private readonly DoctorService _doctorService;

  public DoctorController(DoctorService doctorService)
  {
    _doctorService = doctorService;
  }

  [HttpGet("{id}")]
  public async Task<IActionResult> Get(int id)
  {
    var result = await _doctorService.GetDoctor(id);
    if(result == null)
    {
      return NotFound();
    } 
    return Ok(result);
  }

  [HttpGet()]
  public async Task<IActionResult> GetAll(
    [FromQuery] int? specializationId = null
  )
  {
    var result = await _doctorService.GetDoctors(specializationId);
    return Ok(result);
  }
}