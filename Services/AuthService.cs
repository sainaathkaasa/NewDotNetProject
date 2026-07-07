using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using NewDotNetRandomProject.Data;
using NewDotNetRandomProject.Exceptions;
using NewDotNetRandomProject.Models;
using NewDotNetRandomProject.Repositories;

namespace NewDotNetRandomProject.Services;

public sealed class AuthService(
    JwtOptions jwtOptions,
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await userRepository.GetForLoginAsync(request.UserName);

        if (user is null)
        {
            throw new UserNotFoundException($"User {request.UserName} not Found.");
        }

        if (user is null || !passwordHasher.Verify(user.PasswordSalt, request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid username or password.");
        }

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(jwtOptions.ExpiryMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Role, user.RoleName),
            new("fullName", user.FullName)
        };

        if (user.StudentId is not null)
        {
            claims.Add(new Claim("studentId", user.StudentId.Value.ToString()));
            claims.Add(new Claim("currentYear", user.CurrentYear?.ToString() ?? string.Empty));
        }

        if (user.TeacherId is not null)
        {
            claims.Add(new Claim("teacherId", user.TeacherId.Value.ToString()));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtOptions.Issuer,
            audience: jwtOptions.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
