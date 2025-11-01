using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.LanguageAggregate.Events;

public record LanguageUpdated(Guid BusinessId,
    string Title) : IDomainEvent;
