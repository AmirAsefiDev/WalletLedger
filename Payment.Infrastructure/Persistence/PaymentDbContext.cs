using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Payment.Domain;
using Payment.Infrastructure.Persistence.Idempotency;

namespace Payment.Infrastructure.Persistence;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
    {
    }

    public DbSet<PaymentRequest> PaymentRequests { get; set; }
    public DbSet<ProviderCallbackLog> ProviderCallbackLogs { get; set; }
    public DbSet<IdempotencyRecord> IdempotencyRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}