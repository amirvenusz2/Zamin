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

namespace MiniBlog.Infra.Data.Sql.Queries.Blogs;

public class BlogQueryRepository : BaseQueryRepository<MiniblogQueryDbContext>, IBlogQueryRepository
{
    public BlogQueryRepository(MiniblogQueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<BlogQr?> ExecuteAsync(GetBlogByIdQuery query)
        => await _dbContext.Blogs.Select(c => new BlogQr()
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description
        }).FirstOrDefaultAsync(c => c.Id.Equals(query.BlogId));
}
