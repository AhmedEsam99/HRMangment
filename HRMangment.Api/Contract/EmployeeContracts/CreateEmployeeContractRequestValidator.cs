using FluentValidation;
using HRMangment.Api.Validation.Common;
using HRMangment.Api.Contract.EmployeeContracts;

namespace HRMangment.Api.Validation.EmployeeContracts
{
    public class CreateEmployeeContractRequestValidator : AbstractValidator<CreateEmployeeContractRequest>
    {
        public CreateEmployeeContractRequestValidator()
        {
            RuleFor(x => x.EmployeeId).NotEmpty();
            RuleFor(x => x.Documents).NotNull().Must(d => d.Count > 0)
                .WithMessage("At least one document is required.");

            RuleForEach(x => x.Documents).SetValidator(new UploadEmployeeDocumentFormItemValidator());
        }
    }
}