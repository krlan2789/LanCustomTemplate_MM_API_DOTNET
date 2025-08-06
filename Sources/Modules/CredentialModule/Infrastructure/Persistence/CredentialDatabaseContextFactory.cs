using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CredentialModule.Infrastructure.Persistence;

public class CredentialDatabaseContextFactory : IDesignTimeDbContextFactory<CredentialDatabaseContext>
{
    public CredentialDatabaseContext CreateDbContext(string[] args)
    {
        // Adjust the path to point to the WebAPI project directory
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "WebAPI")))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var optionsBuilder = new DbContextOptionsBuilder<CredentialDatabaseContext>();
        optionsBuilder.UseSqlite(connectionString?.Replace("LanBoutiqueServer", nameof(CredentialModule)));
        return new CredentialDatabaseContext(optionsBuilder.Options);
    }
}
