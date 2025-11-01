using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using MiniBlog.Core.Domain.Entities.TopPostEntities.Entities;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Entities.BlockedPostEntities.Entities
{
    public class BlockedPost : Entity
    {
        public long PostId { get; private set; }
        public string Reason { get; private set; }
        public DateTime BlockedAt { get; private set; }

        public Post Post { get; private set; }

        private BlockedPost() { }

        public BlockedPost(long postId, string reason)
        {
            PostId = postId;
            Reason = reason;
            BlockedAt = DateTime.UtcNow;
        }
        #region Commands
        public static BlockedPost Create(long postId, string reason) => new(postId, reason);
        #endregion
    }

}
