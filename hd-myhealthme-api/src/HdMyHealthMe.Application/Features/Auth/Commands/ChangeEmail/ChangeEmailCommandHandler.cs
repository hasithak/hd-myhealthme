using System.Threading;
using System.Threading.Tasks;
using MediatR;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.Auth.Models;

namespace HdMyHealthMe.Application.Features.Auth.Commands.ChangeEmail;

public class ChangeEmailCommandHandler : IRequestHandler<ChangeEmailCommand, AuthResultDto>
{
    private readonly IIdentityService _identityService;

    public ChangeEmailCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthResultDto> Handle(ChangeEmailCommand request, CancellationToken cancellationToken)
    {
        return await _identityService.ChangeEmailAsync(
            request.UserId,
            request.NewEmail,
            request.CurrentPassword,
            cancellationToken);
    }
}
