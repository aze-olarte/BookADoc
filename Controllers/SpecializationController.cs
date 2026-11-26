using BookADoc.Api.DTOs.Specialization;
using BookADoc.Api.Services;
using BookADoc.Api.Models;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookADoc.Api.Controllers; 

[ApiController]
[Route("api/[controller]")]

public class SpecializationController : ControllerBase
{
  private readonly SpecializationService _specializationService;

  public SpecializationController(SpecializationService specializationService)
  {
    _specializationService = specializationService;
  }

  [HttpPost()]
  [Authorize(Policy = "AdminOnly")]
  public async Task<IActionResult> Add(
    [FromBody] CreateSpecializationDto dto, 
    [FromServices] IValidator<CreateSpecializationDto> validator
  )
  {
    var validationResult = await validator.ValidateAsync(dto);
    if(!validationResult.IsValid) throw new ValidationException(validationResult.Errors);

    var result = await _specializationService.AddSpecialization(dto); 
    if(result == null) throw new ConflictException("Specialization already exists.");
    return Ok(result);
  }

  [HttpDelete("{id}")]
  [Authorize(Policy = "AdminOnly")]
  public async Task<IActionResult> Delete(int id)
  {
    var result = await _specializationService.RemoveSpecialization(id);

    return result switch
    {
      OperationResult.NotFound => NotFound(), 
      OperationResult.HasDependencies => throw new ConflictException("Cannot delete - doctors are using this specialization."),
      _ => NoContent()
    };
  }

  [HttpGet()]
  public async Task<IActionResult> GetAll()
  {
    var result = await _specializationService.GetSpecializations();
    return Ok(result);
  }
}