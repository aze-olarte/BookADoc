using BookADoc.Api.Data;
using BookADoc.Api.DTOs.Appointment;
using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookADoc.Api.Services;

public class AppointmentService
{
  private readonly AppDbContext _context;

  public AppointmentService(AppDbContext context)
  {
    _context = context;
  }

  private static AppointmentResponseDto MapToDto(Appointment appointment) => new AppointmentResponseDto
  {
      Id = appointment.Id, 
      SlotId = appointment.AvailabilitySlotId, 
      UserId = appointment.UserId, 
      PatientName = appointment.User.Name, 
      DoctorName = appointment.AvailabilitySlot.DoctorProfile.User.Name, 
      Specialization = appointment.AvailabilitySlot.DoctorProfile.Specialization.Name, 
      Date = appointment.AvailabilitySlot.Date, 
      StartTime = appointment.AvailabilitySlot.StartTime,
      EndTime = appointment.AvailabilitySlot.EndTime, 
      Status = appointment.Status, 
      Reason = appointment.Reason, 
      Notes = appointment.Notes, 
      BookedAt = appointment.BookedAt
  };

  public async Task<List<AppointmentResponseDto>> GetAllAppointments()
  {
    var results = await _context.Appointments
      .Include(a => a.User)
      .Include(a => a.AvailabilitySlot)
        .ThenInclude(a => a.DoctorProfile)
        .ThenInclude(a => a.User)
      .Include(a => a.AvailabilitySlot)
        .ThenInclude(a => a.DoctorProfile)
        .ThenInclude(a => a.Specialization)
      .ToListAsync();

    return results.Select(MapToDto).ToList();
  }

  public async Task<List<AppointmentResponseDto>> GetMyAppointments(int userId)
  {
      var results = await _context.Appointments
      .Include(a => a.User)
      .Include(a => a.AvailabilitySlot)
        .ThenInclude(a => a.DoctorProfile)
        .ThenInclude(a => a.User)
      .Include(a => a.AvailabilitySlot)
        .ThenInclude(a => a.DoctorProfile)
        .ThenInclude(a => a.Specialization)
      .Where(a => a.UserId == userId)
      .ToListAsync();

      return results.Select(MapToDto).ToList();
  }

  public async Task<AppointmentResponseDto?> GetAppointment(int id)
  {
      var appointment = await _context.Appointments
      .Include(a => a.User)
      .Include(a => a.AvailabilitySlot)
        .ThenInclude(a => a.DoctorProfile)
        .ThenInclude(a => a.User)
      .Include(a => a.AvailabilitySlot)
        .ThenInclude(a => a.DoctorProfile)
        .ThenInclude(a => a.Specialization)
      .FirstOrDefaultAsync(d => d.Id == id);

      if(appointment == null) return null;

      return MapToDto(appointment);
  }

  public async Task<AppointmentResponseDto?> AddAppointment(CreateAppointmentDto dto, int userId)
  {
    var slot = await _context.AvailabilitySlots.FindAsync(dto.SlotId);
    if (slot == null)
      return null;

    if (slot.IsBooked)
      return null;

    slot.IsBooked = true;

    var appointment = new Appointment
    {
      Reason = dto.Reason, 
      UserId = userId, 
      AvailabilitySlotId = dto.SlotId, 
      Status = AppointmentStatus.Pending, 
      BookedAt = DateTime.UtcNow
    };

    _context.Appointments.Add(appointment);
    await _context.SaveChangesAsync(); 

    await _context.Entry(appointment)
        .Reference(a => a.User)
        .LoadAsync();

    await _context.Entry(appointment)
        .Reference(a => a.AvailabilitySlot)
        .LoadAsync();

    await _context.Entry(appointment.AvailabilitySlot)
        .Reference(s => s.DoctorProfile)
        .LoadAsync();

    await _context.Entry(appointment.AvailabilitySlot.DoctorProfile)
        .Reference(d => d.User)
        .LoadAsync();

    await _context.Entry(appointment.AvailabilitySlot.DoctorProfile)
        .Reference(d => d.Specialization)
        .LoadAsync();

    return MapToDto(appointment);
  }

  public async Task<bool> UpdateStatus(int appointmentId, UpdateAppointmentStatusDto dto, string role, int userId)
  {
    var appointment = await _context.Appointments 
      .Include(a => a.AvailabilitySlot)
      .FirstOrDefaultAsync(a => a.Id == appointmentId);

    if(appointment == null) return false;
    if(role == "Patient" && appointment.UserId != userId) return false;
    
    var currentStatus = appointment.Status; 
    var newStatus = dto.Status;

    if(currentStatus == newStatus) return false; 
    if(currentStatus == AppointmentStatus.Cancelled || currentStatus == AppointmentStatus.Completed) return false;

    if(
      role != "Patient" && 
      ((currentStatus == AppointmentStatus.Pending && newStatus == AppointmentStatus.Confirmed) || 
      (currentStatus == AppointmentStatus.Confirmed && newStatus == AppointmentStatus.Completed)
      ))
    {
      appointment.Status = newStatus;
    }
    else if (
      (currentStatus == AppointmentStatus.Pending && newStatus == AppointmentStatus.Cancelled) || 
      (currentStatus == AppointmentStatus.Confirmed && newStatus == AppointmentStatus.Cancelled) 
    )
    {
      appointment.Status = newStatus;
      appointment.AvailabilitySlot.IsBooked = false;
    }
    else
    {
      return false;
    }

    await _context.SaveChangesAsync();
    return true;
  }

  public async Task<bool> UpdateNotes(int appointmentId, UpdateAppointmentNotesDto dto)
  {
    var appointment = await _context.Appointments 
      .FirstOrDefaultAsync(a => a.Id == appointmentId);

    if(appointment == null) return false;
    
    appointment.Notes = dto.Notes;

    await _context.SaveChangesAsync();
    return true;
  }
}