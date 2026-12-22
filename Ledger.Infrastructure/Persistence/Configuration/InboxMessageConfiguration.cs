using Ledger.Infrastructure.Persistence.Inbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Ledger.Infrastructure.Persistence.Configuration;

public sealed class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
{
    public void Configure(EntityTypeBuilder<InboxMessage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();


        builder.Property(x => x.ConsumerName)
            .HasMaxLength(200);

        builder.Property(x => x.ProcessedAtUtc)
            .IsRequired();

        // Index for efficient querying by MessageId and ConsumerName (idempotency check)
        builder.HasIndex(x => new { x.MessageId, x.ConsumerName })
            .HasDatabaseName("IX_InboxMessage_MessageId_ConsumerName")
            .IsUnique();

        builder.ToTable("InboxMessage");
    }
}