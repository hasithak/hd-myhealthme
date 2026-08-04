using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HdMyHealthMe.Application.Common.Interfaces;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HdMyHealthMe.Application.Features.Patients.Queries.GetPatientsList;

public record GetPatientsQuery : IRequest<List<PatientDto>>;

public class GetPatientsQueryHandler : IRequestHandler<GetPatientsQuery, List<PatientDto>>
{
    private readonly IApplicationDbContext _context;

    public GetPatientsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PatientDto>> Handle(GetPatientsQuery request, CancellationToken cancellationToken)
    {
        var patients = await _context.Patients
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return patients.Adapt<List<PatientDto>>();
    }
}
