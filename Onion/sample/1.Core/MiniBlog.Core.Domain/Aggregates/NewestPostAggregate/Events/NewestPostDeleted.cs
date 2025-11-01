using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.NewestPostAggregate.Events;

public record NewestPostDeleted(Guid BusinessId) : IDomainEvent;
