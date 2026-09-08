using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookADoc.Api.DTOs.AvailabilitySlot;

public class UpdateAvailabilitySlotDtoValidator : AbstractValidator<UpdateAvailabilitySlotDto>
{
  public UpdateAvailabilitySlotDtoValidator()
  {
    RuleFor(x => x.Date)
      .NotEmpty().WithMessage("Date is required.")
      .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
      .WithMessage("Date must not be before today.");

    RuleFor(x => x.StartTime)
      .NotEmpty().WithMessage("Start Time is required.");

    RuleFor(x => x.EndTime)
      .NotEmpty().WithMessage("End Time is required.")
      .GreaterThan(x => x.StartTime)
      .WithMessage("End time must be after Start time.");
  }
}