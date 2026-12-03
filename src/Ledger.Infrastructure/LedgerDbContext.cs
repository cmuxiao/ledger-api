using Ledger.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ledger.Infrastructure;

public sealed class LedgerDbContext(DbContextOptions<LedgerDbContext> options) : DbContext(options)
{
    public static readonly Guid DevUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.ToTable(t => t.HasCheckConstraint("ck_users_role", "role in ('User','Admin')"));
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Role).HasConversion<string>();
            e.HasData(new
            {
                Id = DevUserId, Email = "dev@local", PasswordHash = "n/a",
                Role = UserRole.Admin, CreatedAt = DateTimeOffset.Parse("2026-12-01T00:00:00Z")
            });
        });

        b.Entity<Account>(e =>
        {
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_accounts_type", "type in ('Asset','Liability','Equity','Revenue','Expense')");
                t.HasCheckConstraint("ck_accounts_status", "status in ('Active','Frozen','Closed')");
            });
            e.Property(a => a.Currency).HasMaxLength(3).IsFixedLength();
            e.Property(a => a.Type).HasConversion<string>();
            e.Property(a => a.Status).HasConversion<string>();
            // Never cascade: deleting a user must not silently delete ledger accounts.
            e.HasOne<User>().WithMany().HasForeignKey(a => a.OwnerId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}