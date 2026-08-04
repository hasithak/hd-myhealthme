using System;
using System.Collections.Generic;

namespace HdMyHealthMe.Application.Features.LabReports.Models;

public class LabReportDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public DateTimeOffset? ReportDate { get; set; }
    public string? LaboratoryName { get; set; }
    public string? RawAnalysisJson { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public List<LabTestResultDto> TestResults { get; set; } = new();
}
