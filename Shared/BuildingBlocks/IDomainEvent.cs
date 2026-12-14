namespace BuildingBlocks;

public interface IDomainEvent
{
    public Guid EventId { get;  }
    public DateTimeOffset OccurredOn { get;  }
}