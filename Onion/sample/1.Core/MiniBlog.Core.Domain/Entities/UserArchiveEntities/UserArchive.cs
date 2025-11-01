using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using MiniBlog.Core.Domain.Entities.ViewedPostEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Entities.UserArchiveEntities
{
    public class UserArchive : Entity
    {
        public long UserId { get; private set; }
        public long PostId { get; private set; }
        public DateTime ArchivedAt { get; private set; }

        public Person User { get; private set; }
        public Post Post { get; private set; }

        private UserArchive() { }

        public UserArchive(long userId, long postId)
        {
            UserId = userId;
            PostId = postId;
            ArchivedAt = DateTime.UtcNow;
        }
        public static UserArchive Create(long userId, long postId) => new(userId, postId);
    }

}
