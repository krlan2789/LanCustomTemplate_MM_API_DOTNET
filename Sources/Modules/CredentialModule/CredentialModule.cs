using CredentialModule.Application.Abstractions;
using CredentialModule.Application.Factories;
using CredentialModule.Infrastructure.Configurations;
using CredentialModule.Infrastructure.Persistence;
using CredentialModule.Infrastructure.Persistence.Repositories;
using CredentialModule.Infrastructure.Seeders;
using CredentialModule.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shared.Abstractions;
using Shared.Contracts.Public.Interfaces;
using System.Text;

namespace CredentialModule;

public static class CredentialModule
{
	public static IServiceCollection AddCredentialModule(this IServiceCollection services, IConfiguration configuration)
	{
		// Add configuration to the container
		services.Configure<JwtTokenSettings>(configuration.GetSection("Jwt"));

		var connectionString = configuration.GetConnectionString("DefaultConnection");
		services.AddDbContextPool<CredentialDatabaseContext>(options =>
		{
			// options.$(DbContextOptionUsePlaceholder)
			options.UseSqlite(connectionString?.Replace("LanBoutiqueServer", nameof(CredentialModule)));//.LogTo(Console.WriteLine, LogLevel.Information);
		}, 256);

		// Add services to the container
		services
			.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(options =>
			{
				var jwtSettings = configuration.GetSection("Jwt").Get<JwtTokenSettings>();
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = "" + jwtSettings?.Issuer,
					ValidAudience = "" + jwtSettings?.Audience,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("" + jwtSettings?.SecretKey))
				};
			});

		services.AddScoped<ITokenService, JwtTokenService>();
		services.AddScoped<ICredentialReadRepository, CredentialReadRepository>();
		services.AddScoped<ICredentialWriteRepository, CredentialWriteRepository>();
		services.AddScoped<IDatabaseSeeder, CredentialDbSeeder>();
		services.AddSingleton<CredentialHandlerFactory>();
		services.Scan(scan => scan
			.FromAssemblies(typeof(CredentialHandlerFactory).Assembly)
			.AddClasses(classes => classes.Where(type => type.Name.EndsWith("CommandHandler") || type.Name.EndsWith("QueryHandler")))
			.AsSelf()
			.WithScopedLifetime());

		return services;
	}
}
