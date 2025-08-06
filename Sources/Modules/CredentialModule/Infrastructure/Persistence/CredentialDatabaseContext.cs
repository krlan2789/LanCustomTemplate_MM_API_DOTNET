using CredentialModule.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CredentialModule.Infrastructure.Persistence;

public class CredentialDatabaseContext(DbContextOptions<CredentialDatabaseContext> options) : DbContext(options)
{
    public DbSet<RoleEntity> Roles => Set<RoleEntity>();
    public DbSet<UserRoleEntity> UserRoles => Set<UserRoleEntity>();
    public DbSet<AccessTokenEntity> AccessTokens => Set<AccessTokenEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<VerificationTokenEntity> VerificationTokens => Set<VerificationTokenEntity>();
    public DbSet<PendingRegistrationEntity> PendingRegistrations => Set<PendingRegistrationEntity>();
    public DbSet<RateLimitTracking> RateLimitTrackings => Set<RateLimitTracking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoleEntity>(entity =>
        {
            entity.HasQueryFilter(e => e.DeletedAt == null);
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasMany(e => e.UserRoles).WithOne(r => r.Role).HasForeignKey(e => e.RoleId);
        });
        modelBuilder.Entity<UserRoleEntity>(entity =>
        {
            entity.HasQueryFilter(e => e.Role != null && e.Role.DeletedAt == null);
            entity.HasOne(e => e.Role).WithMany(r => r.UserRoles).HasForeignKey(e => e.RoleId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<AccessTokenEntity>(entity =>
        {
            entity.HasIndex(e => e.Token).IsUnique();
        });
        modelBuilder.Entity<RefreshTokenEntity>(entity =>
        {
            entity.HasIndex(e => e.Token).IsUnique();
        });
        modelBuilder.Entity<VerificationTokenEntity>(entity =>
            {
                entity.HasIndex(e => e.Token).IsUnique();
                entity.Property(e => e.VerificationType).HasConversion<byte>();
            }
        );
        modelBuilder.Entity<PendingRegistrationEntity>(entity =>
        {
            entity.HasQueryFilter(e => e.VerifiedAt == null);
            entity.HasIndex(e => e.Email).IsUnique();
        });
        modelBuilder.Entity<RateLimitTracking>();
    }
}
