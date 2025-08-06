using CredentialModule.Infrastructure.Configurations;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Contracts.Public.Interfaces;
using System.Collections.Immutable;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CredentialModule.Infrastructure.Services;

public sealed class JwtTokenService(IOptions<JwtTokenSettings> options, ILogger<ITokenService> logger) : ITokenService
{
    private readonly JwtTokenSettings _options = options.Value;
    private readonly ILogger<ITokenService> _logger = logger;

    public string Generate30DaysToken(string userId, string username, string email)
    {
        return GenerateToken(userId, username, email, TimeSpan.FromDays(30));
    }

    public string Generate90DaysToken(string userId, string username, string email)
    {
        return GenerateToken(userId, username, email, TimeSpan.FromDays(90));
    }

    public string GenerateToken(string userId, string username, string email, TimeSpan expiration)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.PrimarySid, userId),
            new Claim(ClaimTypes.NameIdentifier, username),
            new Claim(ClaimTypes.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("B"))
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.Add(expiration),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal GetPrincipalFromToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)),
            ValidateIssuer = true,
            ValidIssuer = _options.Issuer,
            ValidateAudience = true,
            ValidAudience = _options.Audience,
            ValidateLifetime = true
        };
        return tokenHandler.ValidateToken(token, validationParameters, out _);
    }

    public string GetToken(HttpContext httpContext)
    {
        string[] authorization = httpContext.Request.Headers.Authorization.ToString().Split(" ");
        //_logger.LogDebug("JwtTokenService: {authorization}", string.Join(" ", authorization));
        return authorization[1];
    }

    public string GetUserId(string token)
    {
        return GetUserData(token).First(c => c.Key == ClaimTypes.PrimarySid).Value;
    }

    public string GetUsername(string token)
    {
        return GetUserData(token).First(c => c.Key == ClaimTypes.NameIdentifier).Value;
    }

    public string GetEmail(string token)
    {
        return GetUserData(token).First(c => c.Key == ClaimTypes.Email).Value;
    }

    private ImmutableDictionary<string, string> GetUserData(string token)
    {
        try
        {
            ImmutableDictionary<string, string> userData = GetPrincipalFromToken(token).Claims.ToImmutableDictionary(claim => claim.Type, claim => claim.Value);
            _logger.LogDebug("JwtTokenService: Data.Count={Count}", userData.Count);
            return userData;
        }
        catch (SecurityTokenException e)
        {
            _logger.LogError(e, "JwtTokenService: Error getting UserData from token: {Message}", e.Message);
            return ImmutableDictionary<string, string>.Empty;
        }
    }
}
