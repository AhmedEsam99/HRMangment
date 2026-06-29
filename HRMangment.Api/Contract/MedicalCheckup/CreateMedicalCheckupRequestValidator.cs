using FluentValidation;
using HRMangment.Api.Contract.MedicalCheckup;

namespace HRMangment.Api.Validators.MedicalCheckups
{
    public class CreateMedicalCheckupRequestValidator
        : AbstractValidator<CreateMedicalCheckupRequest>
    {
        public CreateMedicalCheckupRequestValidator()
        {
            RuleFor(x => x.EmployeeName)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Department)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.StartDate)
                .LessThanOrEqualTo(x => x.EndDate)
                .WithMessage("StartDate must be before EndDate");

        }
    }
}
