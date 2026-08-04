using System;
using System.Collections.Generic;

namespace HdMyHealthMe.Application.Features.Auth.Models;

public class AuthResultDto
{
    public bool Succeeded { get; set; }
    public string? Token { get; set; }
    public string? UserId { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public IEnumerable<string>? Errors { get; set; }

    public static AuthResultDto Success(string token, string userId, string email, string firstName, string lastName, DateTime expiresAt)
    {
        return new AuthResultDto
        {
            Succeeded = true,
            Token = token,
            UserId = userId,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            ExpiresAt = expiresAt
        };
    }

    public static AuthResultDto Failure(IEnumerable<string> errors)
    {
        return new AuthResultDto
        {
            Succeeded = false,
            Errors = errors
        };
    }

    public static AuthResultDto Failure(string error)
    {
        return Failure([error]);
    }
}
