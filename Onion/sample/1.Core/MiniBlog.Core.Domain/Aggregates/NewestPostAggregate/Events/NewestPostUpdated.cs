using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.NewestPostAggregate.Events;

public record NewestPostUpdated(Guid BusinessId,
    string Title) : IDomainEvent;
