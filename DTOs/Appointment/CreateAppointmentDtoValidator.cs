using FluentValidation;

namespace BookADoc.Api.DTOs.Appointment;

public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
{
  public CreateAppointmentDtoValidator()
  {
    RuleFor(x => x.SlotId)
      .GreaterThan(0)
      .WithMessage("SlotId should be greater than 0.");

    RuleFor(x => x.Reason)
      .MaximumLength(500)
      .WithMessage("Reason must not exceed 500 characters.");
  }
}