using MiniBlog.Core.RequestResponse.Blogs.Queries.GetById;
using MiniBlog.Core.RequestResponse.Posts.Queries.GetById;

namespace MiniBlog.Core.Contracts.Categorys.Queries;

public interface ICategoryQueryRepository
{
    public Task<BlogQr?> ExecuteAsync(GetBlogByIdQuery query);
}