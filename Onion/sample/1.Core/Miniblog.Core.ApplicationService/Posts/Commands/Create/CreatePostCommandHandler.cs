using MiniBlog.Core.Contracts.Blogs.Commands;
using MiniBlog.Core.Contracts.Posts.Commands;
using MiniBlog.Core.Domain.Aggregates.Blogs.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using MiniBlog.Core.Domain.Common.Enums;
using MiniBlog.Core.RequestResponse.Advertisements.Commands.Create;
using MiniBlog.Core.RequestResponse.Blogs.Commands.Create;
using MiniBlog.Core.RequestResponse.Posts.Commands.Create;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;

namespace MiniBlog.Core.ApplicationService.Posts.Commands.Create;

public sealed class CreatePostCommandHandler : CommandHandler<CreatePostCommand, Guid>
{
    private readonly IPostCommandRepository _postCommandRepository;

    public CreatePostCommandHandler(ZaminServices zaminServices,
                                    IPostCommandRepository postCommandRepository) : base(zaminServices)
    {
        _postCommandRepository = postCommandRepository;
    }

    public override async Task<CommandResult<Guid>> Handle(CreatePostCommand command)
    {
        Post post = Post.Create(command.Title, command.Content,command.UserId,command.CategoryId,command.LanguageId,(PostType) command.Type,true);

        await _postCommandRepository.InsertAsync(post);

        await _postCommandRepository.CommitAsync();

        return Ok(post.BusinessId.Value);
    }
}
