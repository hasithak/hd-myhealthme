using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.LabReports.Models;

namespace HdMyHealthMe.Application.Features.LabReports.Queries.GetLabReports;

public record GetLabReportsQuery(string? UserId = null) : IRequest<List<LabReportDto>>;

public class GetLabReportsQueryHandler : IRequestHandler<GetLabReportsQuery, List<LabReportDto>>
{
    private readonly IApplicationDbContext _context;

    public GetLabReportsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<LabReportDto>> Handle(GetLabReportsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.LabReports
            .Include(x => x.TestResults)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.UserId))
        {
            query = query.Where(x => x.UserId == request.UserId);
        }

        var reports = await query.ToListAsync(cancellationToken);

        return reports
            .OrderByDescending(x => x.CreatedAt)
            .Select(report => new LabReportDto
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
        }).ToList();
    }
}
