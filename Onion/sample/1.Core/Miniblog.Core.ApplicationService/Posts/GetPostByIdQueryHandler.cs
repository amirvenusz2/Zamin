using MiniBlog.Core.Contracts.Posts.Queries;
using MiniBlog.Core.RequestResponse.Posts.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;

namespace MiniBlog.Core.ApplicationService.Posts
{
    public class GetPostByIdQueryHandler : QueryHandler<GetPostByIdQuery, PostReadModel?>
    {
        private readonly IPostQueryRepository _repository;

        public GetPostByIdQueryHandler(ZaminServices zaminServices, IPostQueryRepository repository)
            : base(zaminServices)
        {
            _repository = repository;
        }

        public override async Task<QueryResult<PostReadModel?>> Handle(PostReadModel query)
        {
            var post = await _repository.GetByIdAsync(query.Id);
            return Result(post);
        }
    }

}
