using BookADoc.Api.Data;
using BookADoc.Api.DTOs.Appointment;
using BookADoc.Api.DTOs.Report;
using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookADoc.Api.Services; 

public class ReportService
{
  public readonly AppDbContext _context; 
  public ReportService(AppDbContext context)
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

  public async Task<AppointmentReportDto> GetAppointmentReport()
  {
    var appointments = await _context.Appointments
      .Include(a => a.PatientProfile)
        .ThenInclude(a => a.User)
      .Include(a => a.AvailabilitySlot) 
        .ThenInclude(a => a.DoctorProfile) 
        .ThenInclude(d => d.Specialization) 
      .Include(a => a.AvailabilitySlot) 
        .ThenInclude(a => a.DoctorProfile) 
        .ThenInclude(d => d.User) 
      .ToListAsync(); 

    var statusDictionary = await _context.Appointments
      .GroupBy(a => a.Status)
      .Select(a => new
        {
          Status = a.Key, 
          Count = a.Count()
        })
      .ToDictionaryAsync(
          x => x.Status.ToString(), 
          x => x.Count
      );

    var specializationList = await _context.Appointments 
      .GroupBy(a => a.AvailabilitySlot.DoctorProfile.Specialization.Name)
      .Select(a => new SpecializationCountDto
      {
        Specialization = a.Key, 
        Count = a.Count()
      }).ToListAsync();

    return new AppointmentReportDto
    {
      TotalAppointments = appointments.Count(), 
      ByStatus = statusDictionary, 
      BySpecialization = specializationList, 
      Appointments = appointments.Select(MapToDto).ToList()
    };
  }
}