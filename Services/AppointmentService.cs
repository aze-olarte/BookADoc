using BookADoc.Api.Data;
using BookADoc.Api.DTOs.Appointment;
using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
    PatientProfileId = appointment.PatientProfileId,
    PatientName = appointment.PatientProfile.User.Name,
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
      .Include(a => a.PatientProfile)
        .ThenInclude(a => a.User)
      .Include(a => a.AvailabilitySlot)
        .ThenInclude(a => a.DoctorProfile)
        .ThenInclude(a => a.User)
      .Include(a => a.AvailabilitySlot)
        .ThenInclude(a => a.DoctorProfile)
        .ThenInclude(a => a.Specialization)
      .ToListAsync();

    return results.Select(MapToDto).ToList();
  }

  public async Task<List<AppointmentResponseDto>> GetMyAppointments(int profileId, string role)
  {
    var query = _context.Appointments
        .AsNoTracking()
        .Include(a => a.PatientProfile)
            .ThenInclude(p => p.User)
        .Include(a => a.AvailabilitySlot)
            .ThenInclude(s => s.DoctorProfile)
                .ThenInclude(d => d.User)
        .Include(a => a.AvailabilitySlot)
            .ThenInclude(s => s.DoctorProfile)
                .ThenInclude(d => d.Specialization)
        .AsQueryable();

    query = role == "Doctor"
        ? query.Where(a => a.AvailabilitySlot.DoctorProfileId == profileId)
        : query.Where(a => a.PatientProfileId == profileId);

    var results = await query.ToListAsync();

    return results.Select(MapToDto).ToList();
  }

  public async Task<AppointmentResponseDto?> GetAppointment(int id)
  {
    var appointment = await _context.Appointments
    .Include(a => a.PatientProfile)
      .ThenInclude(a => a.User)
    .Include(a => a.AvailabilitySlot)
      .ThenInclude(a => a.DoctorProfile)
      .ThenInclude(a => a.User)
    .Include(a => a.AvailabilitySlot)
      .ThenInclude(a => a.DoctorProfile)
      .ThenInclude(a => a.Specialization)
    .FirstOrDefaultAsync(d => d.Id == id);

    if (appointment == null) return null;

    return MapToDto(appointment);
  }

  public async Task<AppointmentResponseDto?> AddAppointment(CreateAppointmentDto dto, int patientProfileId)
  {
    var slot = await _context.AvailabilitySlots.FindAsync(dto.SlotId);
    if (slot == null)
      return null;

    if (slot.Date.ToDateTime(slot.StartTime) <= DateTime.UtcNow)
      return null;

    var taken = await _context.Appointments.AnyAsync(a =>
      a.AvailabilitySlotId == dto.SlotId &&
      a.Status != AppointmentStatus.Cancelled);

    if (taken) return null;

    var patientHasSameSlot = await _context.Appointments
      .AsNoTracking()
      .AnyAsync(a =>
        a.PatientProfileId == patientProfileId &&
        a.Status != AppointmentStatus.Cancelled &&
        a.AvailabilitySlot.Date == slot.Date &&
        a.AvailabilitySlot.StartTime < slot.EndTime &&
        a.AvailabilitySlot.EndTime > slot.StartTime);

    if (patientHasSameSlot)
      throw new ConflictException("You already have an appointment during this time.");

    var appointment = new Appointment
    {
      Reason = dto.Reason,
      PatientProfileId = patientProfileId,
      AvailabilitySlotId = dto.SlotId,
      Status = AppointmentStatus.Pending,
      BookedAt = DateTime.UtcNow
    };

    _context.Appointments.Add(appointment);

    try
    {
      await _context.SaveChangesAsync();
    }
    catch (DbUpdateException ex) when (
      ex.InnerException is PostgresException
      {
        SqlState: "23505",
        ConstraintName: "IX_Appointments_AvailabilitySlotId"
      }
    )
    {
      return null;
    }
    return await GetAppointment(appointment.Id);
  }

  public async Task<bool> UpdateStatus(int appointmentId, UpdateAppointmentStatusDto dto, string role, int userId)
  {
    var appointment = await _context.Appointments
      .Include(a => a.AvailabilitySlot)
      .FirstOrDefaultAsync(a => a.Id == appointmentId);

    if (appointment == null) return false;
    if (role == "Patient" && appointment.PatientProfileId != userId) return false;

    var currentStatus = appointment.Status;
    var newStatus = dto.Status;

    if (currentStatus == newStatus) return false;
    if (currentStatus == AppointmentStatus.Cancelled || currentStatus == AppointmentStatus.Completed) return false;

    if (
      role == "Doctor" &&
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

    if (appointment == null) return false;

    appointment.Notes = dto.Notes;

    await _context.SaveChangesAsync();
    return true;
  }
}