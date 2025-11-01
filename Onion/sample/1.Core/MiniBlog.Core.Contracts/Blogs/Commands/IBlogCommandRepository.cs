using MiniBlog.Core.Domain.Aggregates.Blogs.Entities;
using Zamin.Core.Contracts.Data.Commands;

namespace MiniBlog.Core.Contracts.Blogs.Commands;

public interface IBlogCommandRepository : ICommandRepository<Blog, int>
{
}
