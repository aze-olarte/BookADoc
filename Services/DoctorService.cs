using BookADoc.Api.Data;
using BookADoc.Api.DTOs.Doctor;
using BookADoc.Api.DTOs.Specialization;
using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;
using BookADoc.Api.DTOs.AvailabilitySlot;
using BookADoc.Api.DTOs;

namespace BookADoc.Api.Services;

public class DoctorService
{
  private readonly AppDbContext _context;

  public DoctorService(AppDbContext context)
  {
    _context = context;
  }

  public async Task<List<DoctorSummaryDto>> GetDoctors(int? specializationId)
  {
    var query = _context.DoctorProfiles
      .Include(d => d.User)
      .Include(d => d.Specialization)
      .AsQueryable();

    if (specializationId.HasValue)
    {
      query = query.Where(d => d.SpecializationId == specializationId);
    }

    var results = await query.ToListAsync();

    return results.Select(MapToSummaryDto).ToList();
  }

  public async Task<DoctorResponseDto?> GetDoctor(int doctorId)
  {
    var doctor = await _context.DoctorProfiles
    .Include(d => d.User)
    .Include(d => d.Specialization)
    .FirstOrDefaultAsync(d => d.Id == doctorId);
    if (doctor == null) return null;

    return MapToDto(doctor);
  }

  private static DoctorResponseDto MapToDto(DoctorProfile doctor) => new DoctorResponseDto
  {
    Id = doctor.Id,
    Name = doctor.User.Name,
    Email = doctor.User.Email,
    LicenseNumber = doctor.LicenseNumber,
    Bio = doctor.Bio,
    ConsultationFee = doctor.ConsultationFee,
    Specialization = new SpecializationResponseDto
    {
      Id = doctor.Specialization.Id,
      Name = doctor.Specialization.Name
    }
  };

  private static DoctorSummaryDto MapToSummaryDto(DoctorProfile doctor) => new DoctorSummaryDto
  {
    Id = doctor.Id,
    Name = doctor.User.Name,
    Specialization = new SpecializationResponseDto
    {
      Id = doctor.Specialization.Id,
      Name = doctor.Specialization.Name
    }
  };

  public async Task<List<AvailabilitySlotResponseDto>> GetSlotsByDoctor(int doctorProfileId, DateOnly? fromDate = null, DateOnly? toDate = null)
  {
    var now = DateTime.Now;
    var today = DateOnly.FromDateTime(now);
    var timeNow = TimeOnly.FromDateTime(now);

    var query = _context.AvailabilitySlots
        .Where(s => s.DoctorProfileId == doctorProfileId)
        .Where(s => s.Date > today || (s.Date == today && s.StartTime > timeNow));


    if (fromDate.HasValue)
      query = query.Where(s => s.Date >= fromDate.Value);

    if (toDate.HasValue)
      query = query.Where(s => s.Date <= toDate.Value);

    var slots = await query.ToListAsync();

    return slots.Select(s => new AvailabilitySlotResponseDto
    {
      Id = s.Id,
      Date = s.Date,
      StartTime = s.StartTime,
      EndTime = s.EndTime,
      DoctorProfileId = s.DoctorProfileId,
      IsBooked = s.Appointments.Any(a => a.Status != AppointmentStatus.Cancelled),

    }).ToList();
  }

  public async Task<AvailabilitySlotResponseDto?> AddSlot(AvailabilitySlotDto dto, int doctorProfileId)
  {

    var existingSlot = await _context.AvailabilitySlots.FirstOrDefaultAsync(u =>
      u.DoctorProfileId == doctorProfileId &&
      u.Date == dto.Date &&
      u.StartTime == dto.StartTime
    );

    if (existingSlot != null) return null;


    var newSlot = new AvailabilitySlot
    {
      Date = dto.Date,
      DoctorProfileId = doctorProfileId,
      StartTime = dto.StartTime,
      EndTime = dto.EndTime
    };

    _context.AvailabilitySlots.Add(newSlot);
    await _context.SaveChangesAsync();

    return new AvailabilitySlotResponseDto
    {
      Id = newSlot.Id,
      Date = dto.Date,
      DoctorProfileId = doctorProfileId,
      StartTime = dto.StartTime,
      EndTime = dto.EndTime
    };
  }

  public async Task<OperationResult?> UpdateSlot(AvailabilitySlotDto dto, int doctorProfileId)
  {

    var existingSlot = await _context.AvailabilitySlots.FirstOrDefaultAsync(u => u.Id == dto.Id);

    if (existingSlot == null) return OperationResult.NotFound;

    var hasNoDependencies = existingSlot.Appointments.All(a => a.Status == AppointmentStatus.Cancelled);

    if (!hasNoDependencies)
      return OperationResult.HasDependencies;

    var existingDate = await _context.AvailabilitySlots.FirstOrDefaultAsync(u =>
      u.DoctorProfileId == doctorProfileId &&
      u.Date == dto.Date &&
      u.Id != dto.Id &&
      u.StartTime == dto.StartTime
      );

    if (existingDate != null) return null;

    existingSlot.Date = dto.Date;
    existingSlot.StartTime = dto.StartTime;
    existingSlot.EndTime = dto.EndTime;

    _context.AvailabilitySlots.Update(existingSlot);
    await _context.SaveChangesAsync();

    return OperationResult.Success;
  }

  public async Task<OperationResult> RemoveSlot(int slotId)
  {
    var slot = await _context.AvailabilitySlots
        .Include(s => s.Appointments)
        .FirstOrDefaultAsync(s => s.Id == slotId);

    if (slot == null) return OperationResult.NotFound;

    if (slot.Appointments.Any(a => a.Status != AppointmentStatus.Cancelled))
      return OperationResult.HasDependencies;

    _context.Appointments.RemoveRange(slot.Appointments);
    _context.AvailabilitySlots.Remove(slot);
    await _context.SaveChangesAsync();
    return OperationResult.Success;
  }

  public async Task<List<DoctorPatientDto>> GetPatientsByDoctor(int doctorProfileId)
  {
    return await _context.Appointments
      .AsNoTracking()
      .Where(a => a.AvailabilitySlot.DoctorProfileId == doctorProfileId
        && a.Status != AppointmentStatus.Cancelled)
      .GroupBy(a => new
      {
        a.PatientProfileId,
        a.PatientProfile.User.Name,
        a.PatientProfile.User.Email
      })
      .Select(g => new DoctorPatientDto
      {
        PatientProfileId = g.Key.PatientProfileId,
        Name = g.Key.Name,
        Email = g.Key.Email,
        TotalAppointments = g.Count(),
        LastAppointmentDate = g.Max(a => a.AvailabilitySlot.Date)
      })
      .OrderBy(p => p.Name)
      .ToListAsync();
  }
}