using System;
using System.Collections.Generic;
using HdMyHealthMe.Domain.Common;

namespace HdMyHealthMe.Domain.Entities;

public class LabReport : BaseAuditableEntity
{
    public string FileName { get; private set; } = string.Empty;
    public string? PatientName { get; private set; }
    public DateTimeOffset? ReportDate { get; private set; }
    public string? LaboratoryName { get; private set; }
    public string? RawAnalysisJson { get; private set; }
    public string UserId { get; private set; } = string.Empty;

    // Navigation property
    public virtual ApplicationUser? User { get; private set; }

    private readonly List<LabTestResult> _testResults = new();
    public virtual IReadOnlyCollection<LabTestResult> TestResults => _testResults.AsReadOnly();

    // Constructor for EF Core
    private LabReport() { }

    public LabReport(
        string fileName,
        string userId,
        string? patientName = null,
        DateTimeOffset? reportDate = null,
        string? laboratoryName = null,
        string? rawAnalysisJson = null)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name cannot be empty.", nameof(fileName));

        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId cannot be empty.", nameof(userId));

        FileName = fileName;
        UserId = userId;
        PatientName = patientName;
        ReportDate = reportDate;
        LaboratoryName = laboratoryName;
        RawAnalysisJson = rawAnalysisJson;
    }

    public void AddTestResult(LabTestResult testResult)
    {
        if (testResult == null)
            throw new ArgumentNullException(nameof(testResult));

        _testResults.Add(testResult);
    }

    public void AddTestResults(IEnumerable<LabTestResult> testResults)
    {
        if (testResults == null) return;
        foreach (var result in testResults)
        {
            AddTestResult(result);
        }
    }
}
