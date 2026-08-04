using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using HdMyHealthMe.Application.Common.Interfaces;
using HdMyHealthMe.Application.Features.Auth.Models;
using HdMyHealthMe.Domain.Entities;

namespace HdMyHealthMe.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly JwtSettings _jwtSettings;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResultDto> RegisterAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            return AuthResultDto.Failure("User with this email address already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description);
            return AuthResultDto.Failure(errors);
        }

        var (token, expiresAt) = GenerateJwtToken(user);

        return AuthResultDto.Success(
            token: token,
            userId: user.Id,
            email: user.Email!,
            firstName: user.FirstName,
            lastName: user.LastName,
            expiresAt: expiresAt);
    }

    public async Task<AuthResultDto> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return AuthResultDto.Failure("Invalid email or password.");
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
        if (!signInResult.Succeeded)
        {
            return AuthResultDto.Failure("Invalid email or password.");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        var (token, expiresAt) = GenerateJwtToken(user);

        return AuthResultDto.Success(
            token: token,
            userId: user.Id,
            email: user.Email!,
            firstName: user.FirstName,
            lastName: user.LastName,
            expiresAt: expiresAt);
    }

    public async Task<AuthResultDto> ChangeEmailAsync(
        string userId,
        string newEmail,
        string currentPassword,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return AuthResultDto.Failure("User not found.");
        }

        var passwordCheck = await _userManager.CheckPasswordAsync(user, currentPassword);
        if (!passwordCheck)
        {
            return AuthResultDto.Failure("Invalid current password.");
        }

        var existingUserWithNewEmail = await _userManager.FindByEmailAsync(newEmail);
        if (existingUserWithNewEmail != null && existingUserWithNewEmail.Id != user.Id)
        {
            return AuthResultDto.Failure("Email address is already in use by another account.");
        }

        var setEmailResult = await _userManager.SetEmailAsync(user, newEmail);
        if (!setEmailResult.Succeeded)
        {
            return AuthResultDto.Failure(setEmailResult.Errors.Select(e => e.Description));
        }

        // Also update UserName to match email
        await _userManager.SetUserNameAsync(user, newEmail);

        var (token, expiresAt) = GenerateJwtToken(user);

        return AuthResultDto.Success(
            token: token,
            userId: user.Id,
            email: user.Email!,
            firstName: user.FirstName,
            lastName: user.LastName,
            expiresAt: expiresAt);
    }

    private (string Token, DateTime ExpiresAt) GenerateJwtToken(ApplicationUser user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = creds
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(securityToken);

        return (tokenString, expiresAt);
    }
}
