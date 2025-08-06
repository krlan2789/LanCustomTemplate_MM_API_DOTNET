using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationModule.Channels.Email;
using NotificationModule.Contracts;
using NotificationModule.Orchestrators;
using NotificationModule.Persistence;
using NotificationModule.Persistence.Repositories;

namespace NotificationModule;

public static class NotificationModule
{
	public static IServiceCollection AddNotificationModule(this IServiceCollection services, IConfiguration configuration)
	{
		// Add configuration to the container
		services.Configure<EmailSmtpSettings>(configuration.GetSection("EmailSettings"));

		var connectionString = configuration.GetConnectionString("DefaultConnection");
		services.AddDbContextPool<NotificationDatabaseContext>(options =>
		{
			// options.$(DbContextOptionUsePlaceholder)
			options.UseSqlite(connectionString?.Replace("LanBoutiqueServer", nameof(NotificationModule)));//.LogTo(Console.WriteLine, LogLevel.Information);
		}, 256);

		services.AddScoped<INotificationReadRepository, NotificationReadRepository>();
		services.AddScoped<INotificationWriteRepository, NotificationWriteRepository>();

		services.AddSingleton<INotificationPublisher, DefaultNotificationPublisher>();
		services.AddSingleton<INotificationChannel<EmailChannelPayload>, EmailChannel>();

		services.AddHostedService<NotificationChannelDispatcher>();

		return services;
	}
}
