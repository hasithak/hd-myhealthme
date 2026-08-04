using System;
using System.IO;
using System.Linq;
using FluentValidation;

namespace HdMyHealthMe.Application.Features.LabReports.Commands.ProcessLabReport;

public class ProcessLabReportCommandValidator : AbstractValidator<ProcessLabReportCommand>
{
    private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png", ".webp", ".bmp", ".tiff" };

    public ProcessLabReportCommandValidator()
    {
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("File name is required.")
            .Must(HaveAllowedExtension).WithMessage("Invalid file extension. Allowed extensions are PDF and image files (.pdf, .jpg, .jpeg, .png, .webp, .bmp, .tiff).");

        RuleFor(x => x.FileBytes)
            .NotEmpty().WithMessage("File content cannot be empty.")
            .Must(bytes => bytes.Length > 0 && bytes.Length <= 15 * 1024 * 1024)
            .WithMessage("File size must be between 1 byte and 15MB.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required.");
    }

    private bool HaveAllowedExtension(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return false;
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return AllowedExtensions.Contains(ext);
    }
}
