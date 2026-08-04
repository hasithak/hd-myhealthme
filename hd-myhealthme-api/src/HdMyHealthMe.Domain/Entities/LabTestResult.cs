using System;
using HdMyHealthMe.Domain.Common;

namespace HdMyHealthMe.Domain.Entities;

public class LabTestResult : BaseAuditableEntity
{
    public Guid LabReportId { get; private set; }
    public string TestName { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string? Unit { get; private set; }
    public string? Flag { get; private set; }
    public string? ReferenceRange { get; private set; }
    public string? Comments { get; private set; }

    // Navigation property
    public virtual LabReport LabReport { get; private set; } = null!;

    // Constructor for EF Core
    private LabTestResult() { }

    public LabTestResult(
        string testName,
        string value,
        string? unit = null,
        string? flag = null,
        string? referenceRange = null,
        string? comments = null)
    {
        if (string.IsNullOrWhiteSpace(testName))
            throw new ArgumentException("Test name cannot be empty.", nameof(testName));

        TestName = testName;
        Value = value ?? string.Empty;
        Unit = unit;
        Flag = flag;
        ReferenceRange = referenceRange;
        Comments = comments;
    }

    public void SetLabReport(Guid labReportId)
    {
        LabReportId = labReportId;
    }
}
