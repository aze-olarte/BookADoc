using BookADoc.Api.DTOs.AvailabilitySlot;
using BookADoc.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BookADoc.Api.Models;
using BookADoc.Api.Extensions;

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
    if (result == null)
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

  [HttpGet("{id}/slots")]
  [Authorize]
  public async Task<IActionResult> GetSlotsByDoctor(int id, 
      [FromQuery] DateOnly? fromDate = null,
      [FromQuery] DateOnly? toDate = null
  )
  {
    var result = await _doctorService.GetSlotsByDoctor(id, fromDate, toDate);
    return Ok(result);
  }

  [HttpPost("{doctorProfileId}/slots")]
  [Authorize(Policy = "DoctorOnly")]
  public async Task<IActionResult> AddSlot(
    int doctorProfileId,
    [FromBody] AvailabilitySlotDto dto,
    [FromServices] IValidator<AvailabilitySlotDto> validator
  )
  {
    var validationResult = await validator.ValidateAsync(dto);
    if(!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

    var result = await _doctorService.AddSlot(dto, doctorProfileId);
    if (result == null) throw new ConflictException("A slot already exists for this date and time.");
    return Ok(result);
  }

  [HttpPut("{doctorProfileId}/slots")]
  [Authorize(Policy = "DoctorOnly")]
  public async Task<IActionResult> UpdateSlot(
    int doctorProfileId,
    [FromBody] AvailabilitySlotDto dto,
    [FromServices] IValidator<AvailabilitySlotDto> validator
  )
  {
    if (User.GetDoctorProfileId() != doctorProfileId) return Forbid(); 

    var validationResult = await validator.ValidateAsync(dto);
    if(!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

    var result = await _doctorService.UpdateSlot(dto, doctorProfileId);

    return result switch
    {
      OperationResult.NotFound => NotFound(), 
      OperationResult.HasDependencies => Conflict("Cannot update - this slot has been booked."),
      null => throw new ConflictException("A slot already exists for this date and time."),
      _ => NoContent()
    };
  }

  [HttpDelete("{id}/slots/{slotId}")]
  [Authorize(Policy = "DoctorOnly")]
  public async Task<IActionResult> RemoveSlot(int id, int slotId)
  {
    var role = User.FindFirstValue(ClaimTypes.Role);

    if(role == "Doctor")
    {
      var doctorProfileId = User.GetDoctorProfileId();
      if (id != doctorProfileId) return Forbid();
    }

    var result = await _doctorService.RemoveSlot(slotId);


    return result switch
    {
      OperationResult.NotFound => NotFound(), 
      OperationResult.HasDependencies => Conflict("Cannot delete - this slot has been booked."),
      _ => NoContent()
    };
  }

  [HttpGet("{id}/patients")]
  [Authorize(Policy = "DoctorOnly")]
  public async Task<IActionResult> GetPatients(int id)
  {
    if(User.GetDoctorProfileId() != id) return Forbid();
    var result = await _doctorService.GetPatientsByDoctor(id);
    return Ok(result);
  }
}