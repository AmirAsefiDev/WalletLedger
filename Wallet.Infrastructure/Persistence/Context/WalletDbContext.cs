using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Wallet.Infrastructure.Persistence.Idempotency;

namespace Wallet.Infrastructure.Persistence.Context;

public class WalletDbContext : DbContext
{
    public WalletDbContext(DbContextOptions<WalletDbContext> options) : base(options)
    {
    }

    public DbSet<Domain.Wallet> Wallets { get; set; }
    public DbSet<Domain.WalletTransaction> WalletTransactions { get; set; }
    public DbSet<IdempotencyRecord> IdempotencyRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}