using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.LabReports.Models;
using HdMyHealthMe.Domain.Entities;

namespace HdMyHealthMe.Application.Features.LabReports.Commands.ProcessLabReport;

public class ProcessLabReportCommandHandler : IRequestHandler<ProcessLabReportCommand, LabReportDto>
{
    private readonly ILabReportParserService _labReportParserService;
    private readonly IApplicationDbContext _context;

    public ProcessLabReportCommandHandler(
        ILabReportParserService labReportParserService,
        IApplicationDbContext context)
    {
        _labReportParserService = labReportParserService;
        _context = context;
    }

    public async Task<LabReportDto> Handle(ProcessLabReportCommand request, CancellationToken cancellationToken)
    {
        // 1. Send file to Gemini AI parser service
        var analysisResult = await _labReportParserService.ParseLabReportAsync(
            request.FileBytes,
            request.ContentType,
            cancellationToken);

        // Parse optional report date
        DateTimeOffset? parsedReportDate = null;
        if (!string.IsNullOrWhiteSpace(analysisResult.ReportDate) &&
            DateTimeOffset.TryParse(analysisResult.ReportDate, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsedDate))
        {
            parsedReportDate = parsedDate;
        }

        // 2. Instantiate domain entity for LabReport
        var labReport = new LabReport(
            fileName: request.FileName,
            userId: request.UserId,
            patientName: analysisResult.PatientName,
            reportDate: parsedReportDate,
            laboratoryName: analysisResult.LaboratoryName,
            rawAnalysisJson: analysisResult.RawJson
        );

        // 3. Instantiate domain entities for each LabTestResult
        if (analysisResult.TestResults != null && analysisResult.TestResults.Any())
        {
            foreach (var item in analysisResult.TestResults)
            {
                if (string.IsNullOrWhiteSpace(item.TestName)) continue;

                var testResult = new LabTestResult(
                    testName: item.TestName,
                    value: item.Value,
                    unit: item.Unit,
                    flag: item.Flag,
                    referenceRange: item.ReferenceRange,
                    comments: item.Comments
                );

                labReport.AddTestResult(testResult);
            }
        }

        // 4. Save to database
        _context.LabReports.Add(labReport);
        await _context.SaveChangesAsync(cancellationToken);

        // 5. Map to DTO response
        return new LabReportDto
        {
            Id = labReport.Id,
            FileName = labReport.FileName,
            PatientName = labReport.PatientName,
            ReportDate = labReport.ReportDate,
            LaboratoryName = labReport.LaboratoryName,
            RawAnalysisJson = labReport.RawAnalysisJson,
            UserId = labReport.UserId,
            CreatedAt = labReport.CreatedAt,
            TestResults = labReport.TestResults.Select(tr => new LabTestResultDto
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
