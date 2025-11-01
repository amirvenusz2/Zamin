using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Aggregates.UserMediaAggregate.Entities
{
    // Domain/Entities/UserMedia.cs
    public class UserMedia : AggregateRoot
    {
        public long UserId { get; private set; }
        public string MediaPath { get; private set; }
        public DateTime UploadedAt { get; private set; }

        public Person User { get; private set; }

        private UserMedia() { }

        public UserMedia(long userId, string mediaPath)
        {
            UserId = userId;
            MediaPath = mediaPath;
            UploadedAt = DateTime.UtcNow;
        }

        public static UserMedia Create(long userId, string mediaPath)
            => new(userId, mediaPath);
    }

}
