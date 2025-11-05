using MiniBlog.Core.Domain.Aggregates.AdvertisementAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.CategoryAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.LanguageAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Events;
using MiniBlog.Core.Domain.Aggregates.PostRuleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Entities;
using MiniBlog.Core.Domain.Common.Enums;
using MiniBlog.Core.Domain.Entities.MediaEntities.Entities;
using MiniBlog.Core.Domain.Entities.UserArchiveEntities;
using MiniBlog.Core.Domain.Entities.ViewedPostEntities;
using Zamin.Core.Domain.Entities;
using Zamin.Core.Domain.ValueObjects;
namespace MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities
{
    public class Post : AggregateRoot
    {
        public string Title { get; private set; }
        public string Content { get; private set; }
        public long UserId { get; private set; }
        public long CategoryId { get; private set; }
        public long LanguageId { get; private set; }
        public PostType Type { get; private set; }
        public bool IsActive { get; private set; }
        public decimal Rank { get; private set; }
        public int VisitCount { get; set; }
        public Person User { get; private set; }
        public Category Category { get; private set; }
        public Language Language { get; private set; }

        private List<Media> _medias = new();
        public IReadOnlyList<Media> Medias => _medias;
        private readonly List<ViewedPost> _views = new();
        public IReadOnlyCollection<ViewedPost> Views => _views.AsReadOnly();
        private readonly List<UserArchive> _userArchive = new();
        public IReadOnlyCollection<UserArchive> UserViews => _userArchive.AsReadOnly();
        private readonly List<Advertisement> _advertisementuser = new();
        public IReadOnlyCollection<Advertisement> Advertisementuser => _advertisementuser.AsReadOnly();
        private readonly List<SponsorRequest> _sponsorRequestuser = new();
        public IReadOnlyCollection<SponsorRequest> SponsorRequestuser => _sponsorRequestuser.AsReadOnly();
        private PostRule? _rule;
        public PostRule? Rule => _rule;
        private Post() { }
        public static Post Create(string title, string content, long userId, long categoryId, long languageId,PostType postType
            ,bool isActive)
            => new(title, content, userId, categoryId, languageId,postType,isActive);

        public Post(string title, string content, long userId, long categoryId, long languageId, PostType postType, bool isActive)
        {
            Title = title;
            Content = content;
            UserId = userId;
            CategoryId = categoryId;
            LanguageId = languageId;
            Type = postType;
            IsActive = isActive;
            AddEvent(new PostCreated(BusinessId.Value, Title));
        }

        public void Update(string title, string content)
        {
            Title = title;
            Content = content;
            AddEvent(new PostUpdated(BusinessId.Value, Title));
        }
        public void AddView(long viewerId)
        {
            // بررسی اینکه آیا قبلاً دیده شده یا نه
            if (_views.Any(v => v.UserId == viewerId))
                return; // کاربر قبلاً این پست را دیده، پس هیچ کاری نکن

            _views.Add(new ViewedPost(Id, viewerId));
            IncrementViewCount();
        }

        public void IncrementViewCount()=>VisitCount++;
        public void DefineRule(decimal viewerPercent, decimal ownerPercent)
        {
            _rule = new PostRule(Id, viewerPercent, ownerPercent);
        }
    }

}
