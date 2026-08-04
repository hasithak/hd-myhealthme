using System.Threading;
using System.Threading.Tasks;
using MediatR;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.Auth.Models;

namespace HdMyHealthMe.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResultDto>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthResultDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return await _identityService.RegisterAsync(
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            cancellationToken);
    }
}
