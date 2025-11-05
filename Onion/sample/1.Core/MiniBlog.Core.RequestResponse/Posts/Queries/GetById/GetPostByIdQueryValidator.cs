using FluentValidation;
using Microsoft.AspNetCore.Http;
using MiniBlog.Core.RequestResponse.Blogs.Queries.GetById;
using MiniBlog.Core.RequestResponse.Common.LanguageService;
using Zamin.Extensions.Translations.Abstractions;

namespace MiniBlog.Core.RequestResponse.Posts.Queries.GetById;

public class GetPostByIdQueryValidator : AbstractValidator<GetPostByIdQuery>
{
    public IHttpContextAccessor HttpContextAccessor { get; }
    public GetPostByIdQueryValidator(ITranslator translator, IHttpContextAccessor httpContextAccessor)
    {
        HttpContextAccessor = httpContextAccessor;
        var culture = LanguageService.GetLanguage(HttpContextAccessor);
        RuleFor(query => query.PostId)
            .NotEmpty()
            .WithMessage(translator[culture, "Required", nameof(GetPostByIdQuery.PostId)]);
    }
}