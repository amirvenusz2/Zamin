using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Entities.MediaEntities.Entities
{
    public class Media : Entity
    {
        public string Url { get; private set; }
        public long PostId { get; private set; }

        public Post Post { get; private set; }
        public static Media Create(string url, long postId)
        => new(url, postId);
        private Media() { }

        public Media(string url, long postId)
        {
            Url = url;
            PostId = postId;
        }
    }

}
