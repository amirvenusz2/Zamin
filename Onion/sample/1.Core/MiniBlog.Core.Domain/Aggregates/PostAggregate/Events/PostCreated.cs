using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.PostAggregate.Events;

public record PostCreated(Guid BusinessId,
    string Title) : IDomainEvent;