using FluentValidation;

namespace HRMangment.Api.Contract.EmployeeDues
{
    public class CreateEmployeeDueRequestRequestValidator : AbstractValidator<CreateEmployeeDueRequestRequest>
    {
        public CreateEmployeeDueRequestRequestValidator()
        {
            RuleFor(x => x.EmployeeId).NotEmpty();
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }
}