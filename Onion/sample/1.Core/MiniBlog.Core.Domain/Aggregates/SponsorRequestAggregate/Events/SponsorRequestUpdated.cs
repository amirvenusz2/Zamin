using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Events;

public record SponsorRequestUpdated(Guid BusinessId,
    string Title) : IDomainEvent;
