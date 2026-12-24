using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using CustomerProfile.Api.Auth;
using Microsoft.AspNetCore.Mvc;

namespace CustomerProfile.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IConfiguration configuration, JwtTokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        var expectedUsername = configuration["DemoCredentials:Username"]!;
        var expectedPassword = configuration["DemoCredentials:Password"]!;
        if (!CredentialsMatch(request.Username, expectedUsername)
            || !CredentialsMatch(request.Password, expectedPassword))
        {
            return Unauthorized();
        }

        var token = tokenService.CreateToken(request.Username);
        return Ok(new LoginResponse(token.AccessToken, token.ExpiresAt));
    }

    private static bool CredentialsMatch(string provided, string expected)
    {
        var providedHash = SHA256.HashData(Encoding.UTF8.GetBytes(provided));
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        return CryptographicOperations.FixedTimeEquals(providedHash, expectedHash);
    }
}

public sealed class LoginRequest
{
    [Required]
    public required string Username { get; init; }

    [Required]
    public required string Password { get; init; }
}

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAt);
