using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Events;

public record PersonCreated(Guid BusinessId,
    string Title,
    string Description) : IDomainEvent;