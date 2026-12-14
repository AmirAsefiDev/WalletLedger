using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Wallet.Infrastructure.Persistence.Configuration;

internal class WalletConfiguration : IEntityTypeConfiguration<Domain.Wallet>
{
    public void Configure(EntityTypeBuilder<Domain.Wallet> builder)
    {
        builder.ToTable("Wallet");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Currency).HasMaxLength(3).IsUnicode(false);
        builder.HasIndex(x => new { x.UserId, x.Currency }).IsUnique();
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.Ignore(x => x.DomainEvents);
        builder.Ignore(x => x.AvailableMinor);
        builder.Property(x => x.HeldMinor).HasDefaultValue(0);
    }
}