using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Abstractions;
using Shared.Contracts.Internal.Interfaces;
using UserModule.Application.Abstractions;
using UserModule.Application.Factories;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Persistence.Repositories;
using UserModule.Infrastructure.Seeders;
using UserModule.Infrastructure.Services;

namespace UserModule;

public static class UserModule
{
	public static IServiceCollection AddUserModule(this IServiceCollection services, IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection");
		services.AddDbContextPool<UserDatabaseContext>(options =>
		{
			// options.$(DbContextOptionUsePlaceholder)
			options.UseSqlite(connectionString?.Replace("LanBoutiqueServer", nameof(UserModule)));//.LogTo(Console.WriteLine, LogLevel.Information);
		}, 256);

		// Add Shared to the container
		services.AddScoped<IUserManagement, UserService>();
		services.AddScoped<IUserProvider, UserService>();

		services.AddScoped<IUserReadRepository, UserReadRepository>();
		services.AddScoped<IUserWriteRepository, UserWriteRepository>();
		services.AddScoped<IDatabaseSeeder, UserDbSeeder>();
		services.AddSingleton<UserHandlerFactory>();
		services.Scan(scan => scan
			.FromAssemblies(typeof(UserHandlerFactory).Assembly)
			.AddClasses(classes => classes.Where(type => type.Name.EndsWith("CommandHandler") || type.Name.EndsWith("QueryHandler")))
			.AsSelf()
			.WithScopedLifetime());

		return services;
	}
}
