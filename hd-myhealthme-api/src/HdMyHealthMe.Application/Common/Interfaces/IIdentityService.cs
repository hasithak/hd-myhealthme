using System.Threading;
using System.Threading.Tasks;
using HdMyHealthMe.Application.Features.Auth.Models;

namespace HdMyHealthMe.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<AuthResultDto> RegisterAsync(string email, string password, string firstName, string lastName, CancellationToken cancellationToken = default);

    Task<AuthResultDto> LoginAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<AuthResultDto> ChangeEmailAsync(string userId, string newEmail, string currentPassword, CancellationToken cancellationToken = default);
}
