using Microsoft.AspNetCore.Http.Json;
using Prometheus;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;
using CredentialModule;
using EventingModule;
using NotificationModule;
using RagModule;
using UserModule;
using Shared.Abstractions;
using Shared.Utilities;
using ApiGateway;

namespace WebAPI
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add configuration to the container
			builder.Services.Configure<JsonOptions>(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

			// Register your services and shared here
			builder.Services.AddApiGateway();
			builder.Services.AddTransient<IUnitOfWork, EfUnitOfWork>();

			builder.Services
				.AddUserModule(builder.Configuration)
				.AddCredentialModule(builder.Configuration)
				.AddRagModule(
					builder.Configuration,
					Path.Combine(builder.Environment.ContentRootPath, "..", "Sources", "Modules", "RagModule")
				)
				.AddNotificationModule(builder.Configuration)
				.AddEventingModule();

			// Register your database seeder here, before using it
			// builder.Services.AddTransient<DatabaseSeederRunner>();
			builder.Services.AddAuthorization();
			builder.Services.AddOpenApi();

			Console.WriteLine($"ContentRootPath: {builder.Environment.ContentRootPath}");

			var app = builder.Build();

			var currentEnv = app.Environment.IsDevelopment() ? "Dev" : "Prod";
			app.Logger.LogInformation("Environment: {CurrentEnv}", currentEnv);
			if (app.Environment.IsDevelopment())
			{
				// Register the endpoint for viewing the OpenAPI Documentation
				string openApiRoute = "/api/docs/{documentName}/openapi.json";
				app.MapOpenApi(openApiRoute);
				app.MapScalarApiReference("/api/docs/", options =>
				{
					options.HideDownloadButton = true;
					options.Theme = ScalarTheme.Default;
					options.OpenApiRoutePattern = openApiRoute;
					options.Title = (builder.Configuration["AppName"] ?? "Laness") + " - Web API";
				});

				// Migrate the database
				using var scope = app.Services.CreateScope();
				// Run your database seeder here
				// var seederRunner = scope.ServiceProvider.GetRequiredService<DatabaseSeederRunner>();
				// await seederRunner.RunAsync();
			}

			app.UseHsts();
			app.UseHttpsRedirection();
			app.UseStaticFiles();
			app.UseCookiePolicy();
			app.UseRouting();
			app.UseSession();
			app.UseAuthentication();
			app.UseAuthorization();
			app.UseMetricServer();
			app.UseHttpMetrics();
			app.UseDeveloperExceptionPage();
			app.UseApiGatewayMiddlewares();

			app.MapMetrics();
			app.MapApiGatewayEndpoints();

			app.Run();
		}
	}
}
