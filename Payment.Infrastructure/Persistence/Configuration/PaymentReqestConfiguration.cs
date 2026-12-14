using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain;

namespace Payment.Infrastructure.Persistence.Configuration;

internal class PaymentRequestConfiguration : IEntityTypeConfiguration<PaymentRequest>
{
    public void Configure(EntityTypeBuilder<PaymentRequest> builder)
    {
        builder.ToTable("PaymentRequest");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => x.TopUpId).IsUnique();
        builder.Property(x => x.Currency).HasMaxLength(3).IsUnicode(false);
        builder.Property(x => x.ProviderReference).HasMaxLength(100).IsUnicode(false);
        builder.HasIndex(x => x.ProviderReference).IsUnique().HasFilter("[ProviderReference] IS NOT NULL");
        ;
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.Ignore(x => x.DomainEvents);
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32);
    }
}