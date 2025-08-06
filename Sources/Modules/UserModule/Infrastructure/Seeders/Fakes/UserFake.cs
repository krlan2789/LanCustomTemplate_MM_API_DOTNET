using Bogus;
using Core.Utilities;
using System.Text.RegularExpressions;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Infrastructure.Seeders.Fakes;

public class UserFake : Faker<UserEntity>
{
    public UserFake()
    {
        RuleFor(u => u.Fullname, f => f.Name.FullName());
        RuleFor(u => u.Email, f => f.Internet.Email());
        RuleFor(u => u.Username, (f, u) => Regex.Replace("" + u.Email.Split('@')[0], @"[^a-zA-Z0-9_.]", ""));
        RuleFor(u => u.PasswordHash, f => "12345678".Hash());
        RuleFor(u => u.AccountType, f => f.PickRandom<AccountTypeEnum>());
        RuleFor(u => u.CreatedAt, f => f.Date.Past(1));
        RuleFor(u => u.UpdatedAt, f => f.Date.Recent(1));
    }
}
