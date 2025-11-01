using Zamin.Core.Domain.Events;

namespace MiniBlog.Core.Domain.Aggregates.Blogs.Events;

public record BlogDeleted(Guid BusinessId) : IDomainEvent;
