using BookADoc.Api.Data;
using BookADoc.Api.DTOs.Doctor;
using BookADoc.Api.DTOs.Specialization;
using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookADoc.Api.Services;

public class DoctorService
{
  private readonly AppDbContext _context;
  
  public DoctorService(AppDbContext context)
  {
    _context = context;
  }

  public async Task<List<DoctorResponseDto>> GetDoctors(int? specializationId)
  {
    var query =  _context.DoctorProfiles
      .Include(d => d.User)
      .Include(d => d.Specialization) 
      .AsQueryable();

    if(specializationId.HasValue)
    {
      query = query.Where(d => d.SpecializationId == specializationId); 
    }

    var results = await query.ToListAsync();

    return results.Select(MapToDto).ToList();
  }

  public async Task<DoctorResponseDto?> GetDoctor(int doctorId)
  {
    var doctor = await _context.DoctorProfiles
    .Include(d => d.User)
    .Include(d => d.Specialization)
    .FirstOrDefaultAsync(d => d.Id == doctorId);
    if(doctor == null) return null; 

    return MapToDto(doctor);
  }

  private static DoctorResponseDto MapToDto(DoctorProfile doctor) => new DoctorResponseDto
{
    Id = doctor.Id,
    UserId = doctor.User.Id,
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
}