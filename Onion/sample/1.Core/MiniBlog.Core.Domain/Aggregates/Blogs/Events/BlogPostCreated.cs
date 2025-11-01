using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.Blogs.Events;

public record BlogPostCreated(Guid BusinessId,
    Guid BlogBusinessId,
    string Title) : IDomainEvent;
