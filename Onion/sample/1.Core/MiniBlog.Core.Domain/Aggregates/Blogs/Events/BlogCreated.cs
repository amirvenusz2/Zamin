using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.Blogs.Events;

public record BlogCreated(Guid BusinessId,
    string Title,
    string Description) : IDomainEvent;