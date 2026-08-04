using System.Threading;
using System.Threading.Tasks;
using HdMyHealthMe.Application.Features.LabReports.Models;

namespace HdMyHealthMe.Application.Common.Interfaces;

public interface ILabReportParserService
{
    Task<LabReportAnalysisResult> ParseLabReportAsync(byte[] fileBytes, string contentType, CancellationToken cancellationToken = default);
}
