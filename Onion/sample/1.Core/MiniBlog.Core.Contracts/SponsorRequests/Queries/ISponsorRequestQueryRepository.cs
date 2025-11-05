using MiniBlog.Core.RequestResponse.Blogs.Queries.GetById;
using MiniBlog.Core.RequestResponse.Posts.Queries.GetById;

namespace MiniBlog.Core.Contracts.SponsorRequests.Queries;

public interface ISponsorRequestQueryRepository
{
    public Task<BlogQr?> ExecuteAsync(GetBlogByIdQuery query);
}