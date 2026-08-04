using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using HdMyHealthMe.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HdMyHealthMe.Application.Features.Patients.Commands.CreatePatient;

public class CreatePatientCommandValidator : AbstractValidator<CreatePatientCommand>
{
    private readonly IApplicationDbContext _context;

    public CreatePatientCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");

        RuleFor(v => v.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name must not exceed 50 characters.");

        RuleFor(v => v.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .LessThan(DateTime.Today).WithMessage("Date of birth must be in the past.");

        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email address is required.")
            .EmailAddress().WithMessage("Email address is not in a valid format.")
            .MustAsync(BeUniqueEmail).WithMessage("The specified email address is already registered.");

        RuleFor(v => v.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\+?[0-9]{7,15}$").WithMessage("Phone number is not valid.");
    }

    private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
    {
        return !await _context.Patients
            .AnyAsync(p => p.Email.ToLower() == email.ToLower(), cancellationToken);
    }
}
