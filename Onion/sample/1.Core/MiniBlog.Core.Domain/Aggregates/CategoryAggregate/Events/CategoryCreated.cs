using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.CategoryAggregate.Events;

public record CategoryCreated(Guid BusinessId,
    string Title) : IDomainEvent;