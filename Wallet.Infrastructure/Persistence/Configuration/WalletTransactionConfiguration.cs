using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Wallet.Infrastructure.Persistence.Configuration;

internal class WalletTransactionConfiguration : IEntityTypeConfiguration<Domain.WalletTransaction>
{
    public void Configure(EntityTypeBuilder<Domain.WalletTransaction> builder)
    {
        builder.ToTable("WalletTransaction");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasOne<Domain.Wallet>()
            .WithMany()
            .HasForeignKey(x => x.WalletId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(32);
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(x => x.Currency).HasMaxLength(3).IsUnicode(false);
        builder.HasIndex(x => new { x.Type, x.WalletId, x.ReferenceId }).IsUnique();
        builder.HasIndex(x => new { x.WalletId, x.CreatedAt });
        builder.Ignore(x => x.DomainEvents);
    }
}