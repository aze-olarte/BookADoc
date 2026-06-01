using BookADoc.Api.Data;
using BookADoc.Api.DTOs;
using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookADoc.Api.Services;

public class PatientService
{
  private readonly AppDbContext _context;
  
  public PatientService(AppDbContext context)
  {
    _context = context;
  }

  public async Task<List<PatientResponseDto>> GetPatients()
  {
    var users = _context.Users.Where(u => u.Role == Models.Role.Patient);
    var results = await users.ToListAsync();
    return results.Select(MapToDto).ToList();
  }

  private static PatientResponseDto MapToDto(User user) => new PatientResponseDto
  {
    Id = user.Id,
    Name = user.Name,
    Email = user.Email
  };
}