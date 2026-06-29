using FluentValidation;
using HRMangment.Api.Common;
using HRMangment.Api.Contract.Common;

namespace HRMangment.Api.Validation.Common
{
    public class UploadEmployeeDocumentFormItemValidator : AbstractValidator<UploadEmployeeDocumentFormItem>
    {
        public UploadEmployeeDocumentFormItemValidator()
        {
            RuleFor(x => x.File).NotNull();
            RuleFor(x => x.File.Length).GreaterThan(0).WithMessage("File is empty");
            RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);

            When(x => x.ExpiryDate.HasValue, () =>
            {
                RuleFor(x => x.ExpiryDate!.Value)
                    .GreaterThan(DateTime.UtcNow.Date)
                    .WithMessage("ExpiryDate must be in the future");

                RuleFor(x => x.ExpiringDocumentType)
                    .NotEmpty()
                    .WithMessage("ExpiringDocumentType is required when ExpiryDate is provided");
            });

            // IssueDate (if provided) should not be after ExpiryDate
            When(x => x.IssueDate.HasValue && x.ExpiryDate.HasValue, () =>
            {
                RuleFor(x => x.IssueDate!.Value)
                    .LessThanOrEqualTo(x => x.ExpiryDate!.Value)
                    .WithMessage("IssueDate must be <= ExpiryDate");
            });
            When(x => DocumentRules.RequiresExpiry(x.FileType), () =>
            {
                RuleFor(x => x.ExpiryDate)
                    .NotNull()
                    .WithMessage("ExpiryDate is required for this document type");

                RuleFor(x => x.ExpiringDocumentType)
                    .NotEmpty()
                    .WithMessage("ExpiringDocumentType is required for this document type");
            });
        }
    }
}