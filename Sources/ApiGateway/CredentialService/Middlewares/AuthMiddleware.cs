using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Public.Interfaces;

namespace ApiGateway.CredentialService.Middlewares;

public class AuthMiddleware(RequestDelegate next, ILogger<AuthMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<AuthMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext httpContext, ITokenService tokenService)
    {
        var endpoint = httpContext.GetEndpoint();
        if (endpoint != null)
        {
            // Only available for endpoints that has [Authorize]
            var hasAuthorize = endpoint.Metadata.OfType<AuthorizeAttribute>().Any();
            //var userAgent = context.Request.Headers.UserAgent.ToString();
            //_logger.LogInformation("AuthMiddleware: Endpoint: {Endpoint}. User-Agent: {UserAgent}", endpoint, userAgent);
            if (hasAuthorize)
            {
                _logger.LogInformation("AuthMiddleware: Endpoint requires authorization.");
                var currentUser = tokenService.GetUsername(tokenService.GetToken(httpContext));
                if (string.IsNullOrWhiteSpace(currentUser))
                {
                    _logger.LogWarning("AuthMiddleware: Unauthorized user.");
                    httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    var message = "Unauthorized user.";
                    await httpContext.Response.WriteAsync(message);
                    return;
                }
                _logger.LogInformation("AuthMiddleware: Authorized user.");
            }
        }
        await _next(httpContext);
    }
}
