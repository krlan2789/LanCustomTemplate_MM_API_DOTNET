using ApiGateway.CredentialService;
using ApiGateway.CredentialService.Middlewares;
using ApiGateway.RagService;
using ApiGateway.UserService;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace ApiGateway;

public static class RegisterApiGateway
{
	public static IServiceCollection AddApiGateway(this IServiceCollection services)
	{
		services.AddDistributedMemoryCache();
		services.AddSession(options =>
		{
			options.IdleTimeout = TimeSpan.FromMinutes(60 * 2);
			options.Cookie.HttpOnly = true;
			options.Cookie.IsEssential = true;
		});
		return services;
	}

	public static void UseApiGatewayMiddlewares(this IApplicationBuilder app)
	{
		app.UseMiddleware<AuthMiddleware>();
		// Use your other middlewares here
	}

	public static void MapApiGatewayEndpoints(this IEndpointRouteBuilder endpoints)
	{
		var apiGroup = endpoints.MapGroup("/api");
		apiGroup.MapCredentialEndpointGroup();
		apiGroup.MapUserEndpointGroup();
		apiGroup.MapRagEndpointGroup();
		// Map your other endpoints here
	}
}
