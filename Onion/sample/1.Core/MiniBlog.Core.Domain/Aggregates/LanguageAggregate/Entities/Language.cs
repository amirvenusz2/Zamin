using MiniBlog.Core.Domain.Aggregates.LanguageAggregate.Events;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using Zamin.Core.Domain.Entities;
using Zamin.Core.Domain.ValueObjects;

namespace MiniBlog.Core.Domain.Aggregates.LanguageAggregate.Entities
{
    public class Language : AggregateRoot
    {
        public string Code { get; private set; } // fa-IR, en-US
        public string Name { get; private set; }
        public List<Post> Posts { get; set; }
        public bool IsDefault { get; set; }

        private Language() { }
        public static Language Create(string code, string name)
           => new(code, name);
        public Language(string code, string name)
        {
            Code = code;
            Name = name;
            AddEvent(new LanguageCreated(BusinessId.Value, Code));
        }
    }

}
