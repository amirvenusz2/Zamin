using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.LanguageAggregate.Events;

public record LanguageDeleted(Guid BusinessId) : IDomainEvent;
