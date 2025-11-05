using MiniBlog.Core.RequestResponse.Blogs.Queries.GetById;
using Zamin.Core.RequestResponse.Endpoints;
using Zamin.Core.RequestResponse.Queries;

namespace MiniBlog.Core.RequestResponse.Posts.Queries.GetById;

public class GetPostByIdQuery : IQuery<PostQr?> 
{
    public int PostId { get; set; }
    public int UserId { get; set; }

}