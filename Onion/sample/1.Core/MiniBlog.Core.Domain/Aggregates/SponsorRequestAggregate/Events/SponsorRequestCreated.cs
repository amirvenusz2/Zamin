using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Events;

public record SponsorRequestCreated(Guid BusinessId,
    Guid postId) : IDomainEvent;