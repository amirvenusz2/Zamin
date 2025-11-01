using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.AdvertisementAggregate.Events;

public record AdvertisementCreated(Guid BusinessId,
    Guid PostId) : IDomainEvent;