using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain;

namespace Payment.Infrastructure.Persistence.Configuration;

internal class ProviderCallBackLogConfiguration : IEntityTypeConfiguration<ProviderCallbackLog>
{
    public void Configure(EntityTypeBuilder<ProviderCallbackLog> builder)
    {
        builder.ToTable("ProviderCallbackLog");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.ProviderEventId).HasMaxLength(100).IsUnicode(false);
        builder.HasIndex(x => x.ProviderEventId).IsUnique();
        //builder.HasIndex(x => x.PaymentRequestId).IsUnique();
        builder.HasOne<PaymentRequest>()
            .WithMany()
            .HasForeignKey(x => x.PaymentRequestId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.ReportedStatus)
            .HasConversion<string>()
            .HasMaxLength(32);
        builder.Ignore(x => x.DomainEvents);
    }
}