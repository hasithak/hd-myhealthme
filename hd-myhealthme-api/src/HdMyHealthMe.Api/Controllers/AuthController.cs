using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HdMyHealthMe.Application.Features.Auth.Commands.ChangeEmail;
using HdMyHealthMe.Application.Features.Auth.Commands.Login;
using HdMyHealthMe.Application.Features.Auth.Commands.Register;
using HdMyHealthMe.Application.Features.Auth.Models;

namespace HdMyHealthMe.Api.Controllers;

public class AuthController : ApiControllerBase
{
    /// <summary>
    /// Register a new user account.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResultDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<AuthResultDto>> Register(RegisterCommand command)
    {
        var result = await Mediator.Send(command);
        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Sign in with email and password to receive a JWT bearer token.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResultDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    public async Task<ActionResult<AuthResultDto>> Login(LoginCommand command)
    {
        var result = await Mediator.Send(command);
        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Update the current user's email address and receive an updated JWT bearer token.
    /// </summary>
    [Authorize]
    [HttpPut("change-email")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResultDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResultDto>> ChangeEmail(ChangeEmailCommand command)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        command.UserId = userId;

        var result = await Mediator.Send(command);
        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
