using Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UserModule.Domain.Enums;

namespace UserModule.Domain.Entities;

[Table("Users"), Index(nameof(Email), IsUnique = true), Index(nameof(Username), IsUnique = true), Index(nameof(PhoneNumber), IsUnique = true)]
public class UserEntity : BaseSoftDeletableEntity
{
    [Required, MaxLength(255)]
    public required string Fullname { get; set; }

    [Required, MaxLength(128)]
    public required string Email { get; set; }

    [Required, MaxLength(64)]
    public required string Username { get; set; }

    [Required, MaxLength(255)]
    public required string PasswordHash { get; set; }

    [MaxLength(32)]
    public string? PhoneNumber { get; set; }

    [Required]
    public AccountTypeEnum AccountType { get; set; } = AccountTypeEnum.Customer;

    [Required]
    public AccountStatusEnum AccountStatus { get; set; } = AccountStatusEnum.Unverified;

    public string? RoleId { get; set; }

    public UserEntity SetFullname(string? fullname)
    {
        if (!string.IsNullOrWhiteSpace(fullname)) Fullname = fullname;
        return this;
    }

    public UserEntity SetUsername(string? username)
    {
        if (!string.IsNullOrWhiteSpace(username)) Username = username;
        return this;
    }

    public UserEntity SetPhoneNumber(string? phoneNumber)
    {
        if (!string.IsNullOrWhiteSpace(phoneNumber)) PhoneNumber = phoneNumber;
        return this;
    }
}