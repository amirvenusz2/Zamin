using MiniBlog.Core.Domain.Aggregates.Blogs.Entities;
using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;
using Zamin.Core.Domain.Toolkits.ValueObjects;

namespace MiniBlog.Core.Domain.Entities.ViewedPostEntities
{
    public class ViewedPost : Entity
    {
        public long UserId { get; private set; }
        public long PostId { get; private set; }
        public DateTime ViewedAt { get; private set; }

        public Person User { get; private set; }
        public Post Post { get; private set; }

        private ViewedPost() { }

        public ViewedPost(long userId, long postId)
        {
            UserId = userId;
            PostId = postId;
            ViewedAt = DateTime.UtcNow;
        }
        #region Commands
        public static ViewedPost Create(long userId, long postId) => new(userId, postId);
        #endregion
    }

}
