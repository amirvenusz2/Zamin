using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.PostAggregate.Events;

public record PostUpdated(Guid BusinessId,
    string Title) : IDomainEvent;
