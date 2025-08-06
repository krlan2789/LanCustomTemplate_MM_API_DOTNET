using Microsoft.EntityFrameworkCore;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Infrastructure.Persistence;

public class UserDatabaseContext(DbContextOptions<UserDatabaseContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.HasQueryFilter(e => e.DeletedAt == null && e.AccountStatus != AccountStatusEnum.Deleted);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.PhoneNumber).IsUnique();
            entity.Property(e => e.AccountType).HasConversion<byte>();
            entity.Property(e => e.AccountStatus).HasConversion<byte>();
        });
    }
}
