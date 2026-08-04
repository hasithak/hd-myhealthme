using System;
using System.Threading;
using System.Threading.Tasks;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.Patients.Queries.GetPatientsList;
using HdMyHealthMe.Domain.Entities;
using HdMyHealthMe.Domain.Exceptions;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HdMyHealthMe.Application.Features.Patients.Queries.GetPatientById;

public record GetPatientByIdQuery(Guid Id) : IRequest<PatientDto>;

public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, PatientDto>
{
    private readonly IApplicationDbContext _context;

    public GetPatientByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PatientDto> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
    {
        var patient = await _context.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (patient == null)
        {
            throw new NotFoundException(nameof(Patient), request.Id);
        }

        return patient.Adapt<PatientDto>();
    }
}
