using MiniBlog.Core.Domain.Aggregates.CategoryAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.LanguageAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.NewestPostAggregate.Events;
using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Aggregates.NewestPostAggregate.Entities
{
    // Domain/Entities/NewestPost.cs
    public class NewestPost : AggregateRoot
    {
        public string Title { get; private set; }
        public string Content { get; private set; }
        public long UserId { get; private set; }
        public long CategoryId { get; private set; }
        public long LanguageId { get; private set; }
        public string? MediaUrl { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Person User { get; private set; }
        public Category Category { get; private set; }
        public Language Language { get; private set; }
        private NewestPost() { }

        public NewestPost(string title, string content, long userId, long categoryId, long languageId, string? mediaUrl)
        {
            Title = title;
            Content = content;
            UserId = userId;
            CategoryId = categoryId;
            LanguageId = languageId;
            MediaUrl = mediaUrl;
            CreatedAt = DateTime.UtcNow;
            AddEvent(new NewestPostCreated(BusinessId.Value, Title));
        }
        public void Update(string title, string content)
        {
            Title = title;
            Content = content;
            AddEvent(new PostUpdated(BusinessId.Value, Title));
        }
        public static NewestPost Create(string title, string content, long userId, long categoryId, long languageId, string? mediaUrl)
            => new(title, content, userId, categoryId, languageId, mediaUrl);
    }

}
