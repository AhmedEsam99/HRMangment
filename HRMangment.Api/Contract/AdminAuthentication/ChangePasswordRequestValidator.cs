using FluentValidation;
using athr.Abstractions.Consts;
using HRMangment.Api.Contract.AdminAuthentication;

namespace HRMangment.Api.Validators.Account
{
    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password is required.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required.")
                .Matches(RegexPatterns.Password)
                .WithMessage("New password must be at least 8 characters and contain upper, lower, number, and special character.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required.")
                .Equal(x => x.NewPassword)
                .WithMessage("Password confirmation does not match.");
        }
    }
}