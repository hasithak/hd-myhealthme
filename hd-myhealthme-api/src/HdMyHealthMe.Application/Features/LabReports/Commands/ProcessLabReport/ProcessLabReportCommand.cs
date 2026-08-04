using MediatR;
using HdMyHealthMe.Application.Features.LabReports.Models;

namespace HdMyHealthMe.Application.Features.LabReports.Commands.ProcessLabReport;

public record ProcessLabReportCommand(
    string FileName,
    string ContentType,
    byte[] FileBytes,
    string UserId
) : IRequest<LabReportDto>;
