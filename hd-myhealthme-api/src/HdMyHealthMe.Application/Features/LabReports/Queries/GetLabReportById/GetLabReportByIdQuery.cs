using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HdMyHealthMe.Domain.Exceptions;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.LabReports.Models;
using HdMyHealthMe.Domain.Entities;

namespace HdMyHealthMe.Application.Features.LabReports.Queries.GetLabReportById;

public record GetLabReportByIdQuery(Guid Id) : IRequest<LabReportDto>;

public class GetLabReportByIdQueryHandler : IRequestHandler<GetLabReportByIdQuery, LabReportDto>
{
    private readonly IApplicationDbContext _context;

    public GetLabReportByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LabReportDto> Handle(GetLabReportByIdQuery request, CancellationToken cancellationToken)
    {
        var report = await _context.LabReports
            .Include(x => x.TestResults)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (report == null)
        {
            throw new NotFoundException(nameof(LabReport), request.Id);
        }

        return new LabReportDto
        {
            Id = report.Id,
            FileName = report.FileName,
            PatientName = report.PatientName,
            ReportDate = report.ReportDate,
            LaboratoryName = report.LaboratoryName,
            RawAnalysisJson = report.RawAnalysisJson,
            UserId = report.UserId,
            CreatedAt = report.CreatedAt,
            TestResults = report.TestResults.Select(tr => new LabTestResultDto
            {
                Id = tr.Id,
                LabReportId = tr.LabReportId,
                TestName = tr.TestName,
                Value = tr.Value,
                Unit = tr.Unit,
                Flag = tr.Flag,
                ReferenceRange = tr.ReferenceRange,
                Comments = tr.Comments
            }).ToList()
        };
    }
}
