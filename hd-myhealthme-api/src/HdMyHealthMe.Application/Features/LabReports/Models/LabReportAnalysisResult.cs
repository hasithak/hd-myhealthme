using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HdMyHealthMe.Application.Features.LabReports.Models;

public class LabReportAnalysisResult
{
    [JsonPropertyName("patientName")]
    public string? PatientName { get; set; }

    [JsonPropertyName("reportDate")]
    public string? ReportDate { get; set; }

    [JsonPropertyName("laboratoryName")]
    public string? LaboratoryName { get; set; }

    [JsonPropertyName("testResults")]
    public List<ParsedLabTestItem> TestResults { get; set; } = new();

    [JsonPropertyName("rawJson")]
    public string? RawJson { get; set; }
}

public class ParsedLabTestItem
{
    [JsonPropertyName("testName")]
    public string TestName { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    [JsonPropertyName("unit")]
    public string? Unit { get; set; }

    [JsonPropertyName("flag")]
    public string? Flag { get; set; }

    [JsonPropertyName("referenceRange")]
    public string? ReferenceRange { get; set; }

    [JsonPropertyName("comments")]
    public string? Comments { get; set; }
}
