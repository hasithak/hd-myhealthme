using FluentValidation;

namespace HdMyHealthMe.Application.Features.Auth.Commands.ChangeEmail;

public class ChangeEmailCommandValidator : AbstractValidator<ChangeEmailCommand>
{
    public ChangeEmailCommandValidator()
    {
        RuleFor(v => v.NewEmail)
            .NotEmpty().WithMessage("New email address is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(v => v.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required to verify identity.");
    }
}
