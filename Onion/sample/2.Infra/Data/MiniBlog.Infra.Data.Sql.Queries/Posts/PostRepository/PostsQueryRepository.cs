using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Contracts.Advertisements.Queries;
using MiniBlog.Core.Contracts.AppSettings.Queries;
using MiniBlog.Core.Contracts.Blogs.Queries;
using MiniBlog.Core.Contracts.Categorys.Queries;
using MiniBlog.Core.Contracts.Languages.Queries;
using MiniBlog.Core.Contracts.NewestPosts.Queries;
using MiniBlog.Core.Contracts.PostRules.Queries;
using MiniBlog.Core.Contracts.Posts.Queries;
using MiniBlog.Core.Contracts.SponsorRequests.Queries;
using MiniBlog.Core.Contracts.Tickets.Queries;
using MiniBlog.Core.Contracts.Transactions.Queries;
using MiniBlog.Core.Contracts.UserMedias.Queries;
using MiniBlog.Core.RequestResponse.Blogs.Queries.GetById;
using MiniBlog.Core.RequestResponse.Posts.Queries.GetById;
using MiniBlog.Infra.Data.Sql.Queries.Common;
using Zamin.Infra.Data.Sql.Queries;

namespace MiniBlog.Infra.Data.Sql.Queries.Posts.PostRepository;

public class PostsQueryRepository : BaseQueryRepository<MiniblogQueryDbContext>, IPostQueryRepository
{
    public PostsQueryRepository(MiniblogQueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<PostQr?> ExecuteAsync(GetPostByIdQuery query)
        => await _dbContext.Posts.Select(c => new PostQr()
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description
        }).FirstOrDefaultAsync(c => c.Id.Equals(query.PostId));
}
