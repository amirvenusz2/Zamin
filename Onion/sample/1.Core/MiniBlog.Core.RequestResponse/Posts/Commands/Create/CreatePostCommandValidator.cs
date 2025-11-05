using FluentValidation;
using Microsoft.AspNetCore.Http;
using MiniBlog.Core.RequestResponse.Common.LanguageService;
using Zamin.Extensions.Translations.Abstractions;

namespace MiniBlog.Core.RequestResponse.Posts.Commands.Create
{
    public class CreatePostCommandValidator : AbstractValidator<CreatePostCommand>
    {
        public IHttpContextAccessor HttpContextAccessor { get; }
        public CreatePostCommandValidator(ITranslator translator, IHttpContextAccessor httpContextAccessor)
        {
            HttpContextAccessor = httpContextAccessor;
            var culture = LanguageService.GetLanguage(HttpContextAccessor);
            RuleFor(c => c.Title)
                .NotEmpty().WithMessage(translator[culture,"Required", "Title"])
                .MinimumLength(3).WithMessage(translator[culture,"MinimumLength", "Title", "3"])
                .MaximumLength(200).WithMessage(translator[culture, "MaximumLength", "Title", "200"]);

            RuleFor(c => c.Content)
                .NotEmpty().WithMessage(translator[culture, "Required", "Content"])
                .MinimumLength(10).WithMessage(translator[culture, "MinimumLength", "Content", "10"]);

            RuleFor(c => c.UserId)
                .GreaterThan(0).WithMessage(translator[culture, "Required", "UserId"]);

            RuleFor(c => c.CategoryId)
                .GreaterThan(0).WithMessage(translator[culture, "Required", "CategoryId"]);

            RuleFor(c => c.LanguageId)
                .GreaterThan(0).WithMessage(translator[culture, "Required", "LanguageId"]);

            RuleFor(c => c.Type)
                .IsInEnum().WithMessage(translator[culture, "InvalidEnumValue", "Type"]);
           
        }

       
    }
}
