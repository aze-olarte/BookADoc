using System.Security.Claims;
using BookADoc.Api.DTOs.Appointment;
using BookADoc.Api.Models;
using BookADoc.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookADoc.Api.Controllers; 

[ApiController]
[Route("api/[controller]")]

public class AppointmentController: ControllerBase
{
  private readonly AppointmentService _appointmentService; 

  public AppointmentController(AppointmentService appointmentService)
  {
    _appointmentService = appointmentService;
  }

  [HttpGet()]
  [Authorize(Policy = "AdminOnly")]
  public async Task<IActionResult> GetAll()
  {
    var result = await _appointmentService.GetAllAppointments();
    return Ok(result);
  }

  [HttpGet("mine")]
  [Authorize()]
  public async Task<IActionResult> GetMyAppointments()
  {
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var result = await _appointmentService.GetMyAppointments(userId);
    return Ok(result);
  }

  [HttpGet("{id}")]
  [Authorize()]
  public async Task<IActionResult> GetAppointment(int id)
  {
    var result = await _appointmentService.GetAppointment(id);
    if (result == null)
    {
      return NotFound();
    }
    return Ok(result);
  }

  [HttpPost()]
  [Authorize(Policy = "PatientOnly")]
  public async Task<IActionResult> AddAppointment(CreateAppointmentDto dto)
  {
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var result = await _appointmentService.AddAppointment(dto, userId);

    if(result == null) throw new ConflictException("Slot does not exist or is already booked.");
    return Ok(result);
  }

  [HttpPatch("{id}/status")]
  [Authorize()]
  public async Task<IActionResult> UpdateStatus(int id, UpdateAppointmentStatusDto dto)
  {
    var role = User.FindFirstValue(ClaimTypes.Role)!;
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var result = await _appointmentService.UpdateStatus(id, dto, role, userId);
    if (result == false) throw new ConflictException("Invalid status update.");
    return NoContent();
  }

  [HttpPatch("{id}/notes")]
  [Authorize(Policy = "DoctorOnly")]
  public async Task<IActionResult> UpdateNotes(int id, UpdateAppointmentNotesDto dto)
  {
    var result = await _appointmentService.UpdateNotes(id, dto);
    if (result == false) throw new ConflictException("Invalid notes update.");
    return NoContent();
  }
}