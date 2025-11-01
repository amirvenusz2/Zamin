using MiniBlog.Core.Domain.Aggregates.AdvertisementAggregate.Events;
using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;
using Zamin.Core.Domain.ValueObjects;

namespace MiniBlog.Core.Domain.Aggregates.AdvertisementAggregate.Entities
{
    public class Advertisement : AggregateRoot
    {
        public long SponsorUserId { get; private set; }
        public long PostId { get; private set; }
        public string MediaUrl { get; private set; }
        public decimal Budget { get; private set; }

        public Person SponsorUser { get; private set; }
        public Post Post { get; private set; }

        private Advertisement() { }

        public Advertisement(long sponsorUserId, long postId, string mediaUrl, decimal budget)
        {
            SponsorUserId = sponsorUserId;
            PostId = postId;
            MediaUrl = mediaUrl;
            Budget = budget;
            //AddEvent(new AdvertisementCreated(BusinessId.Value, PostId));
        }
        public static Advertisement Create(long sponsorUserId, long postId, string mediaUrl, decimal budget)
            => new(sponsorUserId, postId, mediaUrl, budget);
        public void UpdateBudget(decimal newBudget)
        {
            Budget = newBudget;
            //AddEvent(new AdvertisementUpdated(BusinessId.Value, PostId));
        }
    }

}
