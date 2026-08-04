using System.Threading;
using System.Threading.Tasks;
using MediatR;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.Auth.Models;

namespace HdMyHealthMe.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return await _identityService.LoginAsync(
            request.Email,
            request.Password,
            cancellationToken);
    }
}
