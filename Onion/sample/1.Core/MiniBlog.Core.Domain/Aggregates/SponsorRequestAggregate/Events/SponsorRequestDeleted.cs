using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Events
{
    public record SponsorRequestDeleted(Guid BusinessId) : IDomainEvent;
}
