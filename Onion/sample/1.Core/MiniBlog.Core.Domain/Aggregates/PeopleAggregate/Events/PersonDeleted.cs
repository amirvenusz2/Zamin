using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Events;

public record PersonDeleted(Guid BusinessId) : IDomainEvent;
