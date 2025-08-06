using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Shared.Contracts.Public.Interfaces;

public interface ITokenService
{
    public string Generate30DaysToken(string userId, string username, string email);
    public string Generate90DaysToken(string userId, string username, string email);
    public string GenerateToken(string userId, string username, string email, TimeSpan expiration);
    public ClaimsPrincipal GetPrincipalFromToken(string token);
    public string GetToken(HttpContext httpContext);
    public string GetUserId(string token);
    public string GetUsername(string token);
    public string GetEmail(string token);
}