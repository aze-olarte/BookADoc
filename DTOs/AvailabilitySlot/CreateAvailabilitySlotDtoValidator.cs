using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookADoc.Api.DTOs.AvailabilitySlot;

public class CreateAvailabilitySlotDtoValidator : AbstractValidator<CreateAvailabilitySlotDto>
{
  public CreateAvailabilitySlotDtoValidator()
  {

    RuleFor(x => x.Date)
      .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
      .WithMessage("Date must not be before today.");

    RuleFor(x => x.EndTime)
      .GreaterThan(x => x.StartTime)
      .WithMessage("End time must be after Start time.");
  }
}