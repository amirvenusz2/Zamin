using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Events;

public record PersonUpdated(Guid BusinessId,
    string FirstName,
    string LastName) : IDomainEvent;
