using Ledger.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ledger.Infrastructure.Persistence.Configuration;

internal class LedgerAccountConfiguration : IEntityTypeConfiguration<LedgerAccount>
{
    public void Configure(EntityTypeBuilder<LedgerAccount> builder)
    {
        builder.ToTable("LedgerAccount");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.Type, x.ExternalAccountId, x.Currency }).IsUnique()
            .HasFilter("[ExternalAccountId] IS NOT NULL");
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.Currency).HasMaxLength(3).IsUnicode(false);
        builder.Property(x => x.Code).HasMaxLength(64).IsUnicode(false);

        builder.Ignore(x => x.DomainEvents);
        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(32);
        builder.HasData(new
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Code = "ASSET_BANK_MAIN",
            Type = AccountType.Asset,
            ExternalAccountId = (Guid?)null,
            Currency = "USD",
            CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        });
    }
}

internal class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("JournalEntry");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.ReferenceId, x.ReferenceType }).IsUnique();
        builder.Property(x => x.Description).HasMaxLength(250);
        builder.Property(x => x.ReferenceType)
            .HasConversion<string>()
            .HasMaxLength(32);
        builder.Ignore(x => x.DomainEvents);
        builder.HasMany(x => x.LineItems)
            .WithOne()
            .HasForeignKey(x => x.JournalEntryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Metadata.FindNavigation(nameof(JournalEntry.LineItems))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal class JournalLineItemConfiguration : IEntityTypeConfiguration<JournalLineItem>
{
    public void Configure(EntityTypeBuilder<JournalLineItem> builder)
    {
        builder.ToTable("JournalLineItem");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Currency).HasMaxLength(3).IsUnicode(false);
        builder.HasOne<LedgerAccount>()
            .WithMany()
            .HasForeignKey(x => x.LedgerAccountId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Direction)
            .HasConversion<string>()
            .HasMaxLength(16);
    }
}