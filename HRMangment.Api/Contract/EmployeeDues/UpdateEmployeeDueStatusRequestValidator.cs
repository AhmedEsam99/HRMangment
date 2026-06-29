using FluentValidation;

namespace HRMangment.Api.Contract.EmployeeDues
{
    public class UpdateEmployeeDueStatusRequestValidator : AbstractValidator<UpdateEmployeeDueStatusRequest>
    {
        public UpdateEmployeeDueStatusRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Status)
                .NotEmpty()
                .Must(s => s is "Pending" or "Paid" or "Rejected")
                .WithMessage("Status must be Pending, Paid, or Rejected");
        }
    }
}