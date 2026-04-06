using BookADoc.Api.Data;
using BookADoc.Api.DTOs.Specialization;
using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookADoc.Api.Services;

public class SpecializationService
{
  private readonly AppDbContext _context; 

  public SpecializationService (AppDbContext context)
  {
    _context = context;
  }

  public async Task<List<SpecializationResponseDto>> GetSpecializations()
  {
    var results = await _context.Specializations.ToListAsync();

    return results.Select(r => new SpecializationResponseDto
    {
      Id = r.Id, 
      Name = r.Name
    }).ToList();
  }

  public async Task<SpecializationResponseDto?> AddSpecialization(CreateSpecializationDto dto)
  {
    var existingSpecialization = await _context.Specializations.FirstOrDefaultAsync(u => u.Name.ToLower() == dto.Name.ToLower()); 
    if(existingSpecialization != null)
    {
      return null;
    }

    var specialization = new Specialization
    {
      Name = dto.Name
    };

    _context.Specializations.Add(specialization);
    await _context.SaveChangesAsync(); 

    return new SpecializationResponseDto
    {
      Id = specialization.Id, 
      Name = specialization.Name
    };
  }

  public async Task<DeleteResult> RemoveSpecialization(int specializationId)
  {
    var specialization = await _context.Specializations.FirstOrDefaultAsync(u => u.Id == specializationId); 
    if(specialization == null)
    {
      return DeleteResult.NotFound;
    }

    var hasDoctor = await _context.DoctorProfiles.AnyAsync(d => d.SpecializationId == specializationId);
    if(hasDoctor) return DeleteResult.HasDependencies;

    _context.Specializations.Remove(specialization);
    await _context.SaveChangesAsync(); 
    return DeleteResult.Success;
  }
}