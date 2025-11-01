using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Aggregates.PostRuleAggregate.Entities
{
    // Domain/Entities/PostRule.cs
    public class PostRule : AggregateRoot
    {
        public long PostId { get; private set; }
        public decimal ViewerSharePercent { get; private set; }
        public decimal OwnerSharePercent { get; private set; }

        public Post Post { get; private set; }

        private PostRule() { }

        public PostRule(long postId, decimal viewerSharePercent, decimal ownerSharePercent)
        {
            PostId = postId;
            ViewerSharePercent = viewerSharePercent;
            OwnerSharePercent = ownerSharePercent;
        }

        public static PostRule Create(long postId, decimal viewerSharePercent, decimal ownerSharePercent)
            => new(postId, viewerSharePercent, ownerSharePercent);
    }

}
