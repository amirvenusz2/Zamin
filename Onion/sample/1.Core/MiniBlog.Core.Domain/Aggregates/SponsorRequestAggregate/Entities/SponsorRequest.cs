using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Events;
using Zamin.Core.Domain.Entities;
using Zamin.Core.Domain.ValueObjects;

namespace MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Entities
{
    public class SponsorRequest : AggregateRoot
    {
        public long SponsorUserId { get; private set; }
        public long PostId { get; private set; }
        public decimal OfferedAmount { get; private set; }
        public SponsorRequestStatus Status { get; private set; }

        public Person SponsorUser { get; private set; }
        public Post Post { get; private set; }

        private SponsorRequest() { }
        public static SponsorRequest Create(long sponsorUserId, long postId, decimal offeredAmount)
            => new(sponsorUserId, postId, offeredAmount);
        public SponsorRequest(long sponsorUserId, long postId, decimal offeredAmount)
        {
            SponsorUserId = sponsorUserId;
            PostId = postId;
            OfferedAmount = offeredAmount;
            Status = SponsorRequestStatus.Pending;
           // AddEvent(new SponsorRequestCreated(BusinessId.Value, PostId));
        }

        public void Approve() { Status = SponsorRequestStatus.Approved; }
        public void Reject() { Status = SponsorRequestStatus.Rejected; }
    }

    public enum SponsorRequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

}
