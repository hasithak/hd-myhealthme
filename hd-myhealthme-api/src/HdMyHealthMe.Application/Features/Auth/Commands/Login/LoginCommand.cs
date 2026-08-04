using MediatR;
using HdMyHealthMe.Application.Features.Auth.Models;

namespace HdMyHealthMe.Application.Features.Auth.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<AuthResultDto>;
