using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HdMyHealthMe.Application.Features.Patients.Commands.CreatePatient;
using HdMyHealthMe.Application.Features.Patients.Queries.GetPatientById;
using HdMyHealthMe.Application.Features.Patients.Queries.GetPatientsList;

namespace HdMyHealthMe.Api.Controllers;

public class PatientsController : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<PatientDto>))]
    public async Task<ActionResult<List<PatientDto>>> Get()
    {
        return await Mediator.Send(new GetPatientsQuery());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PatientDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<PatientDto>> GetById(Guid id)
    {
        return await Mediator.Send(new GetPatientByIdQuery(id));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Guid))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<Guid>> Create(CreatePatientCommand command)
    {
        var id = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }
}
