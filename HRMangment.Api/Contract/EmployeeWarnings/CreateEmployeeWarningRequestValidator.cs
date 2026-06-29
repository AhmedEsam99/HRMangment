using FluentValidation;
using HRMangment.Api.Validation.Common;
using HRMangment.Api.Contract.EmployeeWarnings;

namespace HRMangment.Api.Validation.EmployeeWarnings
{
    public class CreateEmployeeWarningRequestValidator : AbstractValidator<CreateEmployeeWarningRequest>
    {
        public CreateEmployeeWarningRequestValidator()
        {
            RuleFor(x => x.EmployeeId).NotEmpty();
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
            RuleFor(x => x.ActionTaken).NotEmpty().MaximumLength(500);
            RuleFor(x => x.DeductionAmount).GreaterThanOrEqualTo(0).When(x => x.DeductionAmount.HasValue);

            When(x => x.Documents != null && x.Documents.Count > 0, () =>
            {
                RuleForEach(x => x.Documents!)
                    .SetValidator(new UploadEmployeeDocumentFormItemValidator());
            });
        }
    }
}