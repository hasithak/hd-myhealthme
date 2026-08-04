using System;

namespace HdMyHealthMe.Application.Features.LabReports.Models;

public class LabTestResultDto
{
    public Guid Id { get; set; }
    public Guid LabReportId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public string? Flag { get; set; }
    public string? ReferenceRange { get; set; }
    public string? Comments { get; set; }
}
