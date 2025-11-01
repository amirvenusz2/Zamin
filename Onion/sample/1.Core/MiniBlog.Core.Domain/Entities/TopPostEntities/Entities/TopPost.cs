using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using MiniBlog.Core.Domain.Entities.ViewedPostEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Entities.TopPostEntities.Entities
{
    public class TopPost : Entity
    {
        public long PostId { get; private set; }
        public int Rank { get; private set; }

        public Post Post { get; private set; }

        private TopPost() { }

        public TopPost(long postId, int rank)
        {
            PostId = postId;
            Rank = rank;
        }
        #region Commands
        public static TopPost Create(long postId, int rank) => new(postId, rank);
        #endregion
    }

}
