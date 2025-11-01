using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.PostAggregate.Events;

public record PostDeleted(Guid BusinessId) : IDomainEvent;
