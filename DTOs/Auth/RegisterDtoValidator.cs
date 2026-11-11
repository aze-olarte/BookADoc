using BookADoc.Api.Models;
using FluentValidation;
namespace BookADoc.Api.DTOs.Auth;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
  public RegisterDtoValidator()
  {
    RuleFor(x => x.Name)
      .NotEmpty().WithMessage("Name is required.")
      .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

    RuleFor(x => x.Email)
      .NotEmpty().WithMessage("Email is required")
      .EmailAddress().WithMessage("Invalid email format.");

    RuleFor(x => x.Password)
      .NotEmpty().WithMessage("Password is required")
      .MinimumLength(8).WithMessage("Password must be at least 8 characters")
      .Matches("[A-Z]").WithMessage("Password must contain at least least one uppercase character")
      .Matches("[0-9]").WithMessage("Password must contain at least one number.");

    RuleFor(x => x.Role)
      .IsInEnum().WithMessage("Invalid role")
      .Must(r => r == Role.Patient || r == Role.Doctor)
      .WithMessage("Role must be Patient or Doctor.");

    RuleFor(x => x.LicenseNumber)
      .NotEmpty().WithMessage("License number is required for Doctors.")
      .When(x => x.Role == Role.Doctor);

    RuleFor(x => x.SpecializationId)
      .NotEmpty().WithMessage("Specialization is required for Doctors.")
      .When(x => x.Role == Role.Doctor);

    RuleFor(x => x.ConsultationFee)
      .NotNull().WithMessage("Consultation fee is required for Doctors.")
      .GreaterThan(0).WithMessage("Consultation fee must be greater than 0.")
      .When(x => x.Role == Role.Doctor);
  }
}