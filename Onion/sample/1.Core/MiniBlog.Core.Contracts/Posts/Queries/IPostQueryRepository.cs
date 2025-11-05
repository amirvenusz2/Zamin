using MiniBlog.Core.RequestResponse.Blogs.Queries.GetById;
using MiniBlog.Core.RequestResponse.Posts.Queries.GetById;
//using MiniBlog.Core.RequestResponse.Posts.Queries;

namespace MiniBlog.Core.Contracts.Posts.Queries;

public interface IPostQueryRepository
{
    public Task<PostQr?> ExecuteAsync(GetPostByIdQuery query);
}
