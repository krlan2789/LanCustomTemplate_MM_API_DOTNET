using Core.Utilities;
using Shared.Abstractions;
using System.Text.RegularExpressions;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Seeders.Fakes;

namespace UserModule.Infrastructure.Seeders;

public class UserDbSeeder(UserDatabaseContext dbContext) : IDatabaseSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!dbContext.Users.Any())
        {
            // Create Users
            var emails = new HashSet<string>();
            var usernames = new HashSet<string>();
            emails.Add("bella@lavendery.com");
            emails.Add("berliana@redbell.com");
            emails.Add("eden@garden.com");
            usernames.Add("bella");
            usernames.Add("berliana");
            usernames.Add("eden");
            var users = Enumerable.Range(0, emails.Count).Select(x =>
            {
                Console.WriteLine($"Creating user {x + 1} of 128: {emails.ElementAt(x)} ({usernames.ElementAt(x)})");
                return new UserEntity
                {
                    Fullname = Faker.Name.FullName(),
                    Email = emails.ElementAt(x),
                    Username = usernames.ElementAt(x),
                    PasswordHash = "12345678".Hash(),
                    AccountType = AccountTypeEnum.Customer,
                };
            }).ToList();

            UserFake userFake = new();
            users.AddRange(userFake.Generate(120));
            dbContext.Users.AddRange(users);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
