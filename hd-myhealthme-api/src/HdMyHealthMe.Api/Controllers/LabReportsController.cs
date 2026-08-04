using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.LabReports.Commands.ProcessLabReport;
using HdMyHealthMe.Application.Features.LabReports.Models;
using HdMyHealthMe.Application.Features.LabReports.Queries.GetLabReportById;
using HdMyHealthMe.Application.Features.LabReports.Queries.GetLabReports;

namespace HdMyHealthMe.Api.Controllers;

[Authorize]
public class LabReportsController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUserService;

    public LabReportsController(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Upload and process a medical lab report (PDF or Image) using Gemini AI.
    /// Extracts lab test names, values, flags, and reference ranges into JSON and saves to database.
    /// </summary>
    /// <param name="file">PDF or image file of the lab report.</param>
    [HttpPost("process")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(LabReportDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LabReportDto>> ProcessReport(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid file upload",
                Detail = "Please provide a valid PDF or Image file."
            });
        }

        var userId = _currentUserService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        var fileBytes = memoryStream.ToArray();

        var command = new ProcessLabReportCommand(
            FileName: file.FileName,
            ContentType: file.ContentType,
            FileBytes: fileBytes,
            UserId: userId
        );

        var result = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Get all processed lab reports for the currently logged-in user.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<LabReportDto>))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<LabReportDto>>> GetMyReports()
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        return await Mediator.Send(new GetLabReportsQuery(userId));
    }

    /// <summary>
    /// Get a specific lab report by ID with all extracted test results.
    /// </summary>
    /// <param name="id">Lab Report ID</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LabReportDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LabReportDto>> GetById(Guid id)
    {
        return await Mediator.Send(new GetLabReportByIdQuery(id));
    }
}
