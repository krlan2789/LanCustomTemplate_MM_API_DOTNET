using CredentialModule.Infrastructure.Persistence;
using Shared.Abstractions;

namespace CredentialModule.Infrastructure.Seeders;

public class CredentialDbSeeder(/*CredentialDatabaseContext dbContext*/) : IDatabaseSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        Console.WriteLine("Seeding database...");
        await Task.CompletedTask;
    }
}
