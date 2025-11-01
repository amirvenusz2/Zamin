using MiniBlog.Core.Domain.Aggregates.CategoryAggregate.Events;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using Zamin.Core.Domain.Entities;
using Zamin.Core.Domain.ValueObjects;

namespace MiniBlog.Core.Domain.Aggregates.CategoryAggregate.Entities
{
    public class Category : AggregateRoot<long>
    {
        public string Title { get; private set; }
        public string Description { get; private set; }
        public List<Post> Posts { get; set; }
        public bool IsActive { get; set; }

        private Category() { }
        public static Category Create(string title, string description)
          => new(title, description);
        public Category(string title, string description)
        {
            Title = title;
            Description = description;
            AddEvent(new CategoryCreated(BusinessId.Value, Title));
        }
        public void Update(string title, string description)
        {
            Title = title;
            Description = description;
            AddEvent(new CategoryUpdated(BusinessId.Value, Title));
        }
    }

}
