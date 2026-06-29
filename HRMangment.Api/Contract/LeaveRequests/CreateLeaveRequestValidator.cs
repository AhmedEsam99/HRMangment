using FluentValidation;
using HRMangment.Api.Contract.LeaveRequests;

namespace HRMangment.Api.Validation.LeaveRequests
{
    public class CreateLeaveRequestValidator : AbstractValidator<CreateLeaveRequest>
    {
        public CreateLeaveRequestValidator()
        {
            RuleFor(x => x.EmployeeId).NotEmpty();
            RuleFor(x => x.LeaveType).NotEmpty().MaximumLength(100);
            RuleFor(x => x.FromDate).NotEmpty();
            RuleFor(x => x.ToDate).NotEmpty();
            RuleFor(x => x).Must(x => x.ToDate.Date >= x.FromDate.Date)
                .WithMessage("ToDate must be >= FromDate");
            RuleFor(x => x.Reason).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Reason));

            When(x => x.Documents != null && x.Documents.Count > 0, () =>
            {
                RuleForEach(x => x.Documents!)
                    .SetValidator(new HRMangment.Api.Validation.Common.UploadEmployeeDocumentFormItemValidator());
            });
        }
    }

    public class DecisionLeaveRequestValidator : AbstractValidator<DecisionLeaveRequest>
    {
        public DecisionLeaveRequestValidator()
        {
            RuleFor(x => x.LeaveRequestId).NotEmpty();
            RuleFor(x => x.Notes).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Notes));
        }
    }
}