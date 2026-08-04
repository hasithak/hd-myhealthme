using System.Text.Json.Serialization;
using MediatR;
using HdMyHealthMe.Application.Features.Auth.Models;

namespace HdMyHealthMe.Application.Features.Auth.Commands.ChangeEmail;

public record ChangeEmailCommand(
    string NewEmail,
    string CurrentPassword
) : IRequest<AuthResultDto>
{
    [JsonIgnore]
    public string UserId { get; set; } = string.Empty;
}
