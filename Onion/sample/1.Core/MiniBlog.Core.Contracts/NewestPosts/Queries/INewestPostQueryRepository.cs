using MiniBlog.Core.RequestResponse.Blogs.Queries.GetById;
using MiniBlog.Core.RequestResponse.Posts.Queries.GetById;

namespace MiniBlog.Core.Contracts.NewestPosts.Queries;

public interface INewestPostQueryRepository
{
    public Task<BlogQr?> ExecuteAsync(GetBlogByIdQuery query);
}