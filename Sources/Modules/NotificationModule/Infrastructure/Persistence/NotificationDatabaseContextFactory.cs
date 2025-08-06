using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using NotificationModule.Persistence;

namespace NotificationModule.Infrastructure.Persistence;

public class NotificationDatabaseContextFactory : IDesignTimeDbContextFactory<NotificationDatabaseContext>
{
    public NotificationDatabaseContext CreateDbContext(string[] args)
    {
        // Adjust the path to point to the WebAPI project directory
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "WebAPI")))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var optionsBuilder = new DbContextOptionsBuilder<NotificationDatabaseContext>();
        optionsBuilder.UseSqlite(connectionString?.Replace("LanBoutiqueServer", nameof(NotificationModule)));
        return new NotificationDatabaseContext(optionsBuilder.Options);
    }
}
