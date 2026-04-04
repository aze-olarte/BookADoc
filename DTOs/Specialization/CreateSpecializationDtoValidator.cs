using FluentValidation;

namespace BookADoc.Api.DTOs.Specialization;

public class CreateSpecializationDtoValidator: AbstractValidator<CreateSpecializationDto>
{
  public CreateSpecializationDtoValidator()
  {
    RuleFor(x => x.Name)
      .NotEmpty().WithMessage("Name is required.");
  }
}