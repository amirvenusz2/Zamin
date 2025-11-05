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
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;

namespace MiniBlog.Core.ApplicationService.Blogs.Queries.GetById;

public class GetBlogByIdQueryHandler : QueryHandler<GetBlogByIdQuery, BlogQr?>
{
    private readonly IBlogQueryRepository _blogQueryRepository;

    public GetBlogByIdQueryHandler(ZaminServices zaminServices,
                                   IBlogQueryRepository blogQueryRepository) : base(zaminServices)
    {
        _blogQueryRepository = blogQueryRepository;
    }

    public override async Task<QueryResult<BlogQr?>> Handle(GetBlogByIdQuery query)
    {
        var blog = await _blogQueryRepository.ExecuteAsync(query);

        return Result(blog);
    }
}
