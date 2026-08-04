using System;
using MediatR;

namespace HdMyHealthMe.Application.Features.Patients.Commands.CreatePatient;

public record CreatePatientCommand : IRequest<Guid>
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public DateTime DateOfBirth { get; init; }
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
}
