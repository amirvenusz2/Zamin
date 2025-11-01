using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Aggregates.TransactionAggregate.Entities
{
    // Domain/Entities/Transaction.cs
    public class Transaction : AggregateRoot
    {
        public long UserId { get; private set; }
        public decimal Amount { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public long? SponsorRequestId { get; private set; }

        public Person User { get; private set; }
        public SponsorRequest? SponsorRequest { get; private set; }

        private Transaction() { }

        public Transaction(long userId, decimal amount, string title, string description, long? sponsorRequestId = null)
        {
            UserId = userId;
            Amount = amount;
            Title = title;
            Description = description;
            SponsorRequestId = sponsorRequestId;
            CreatedAt = DateTime.UtcNow;
        }

        public static Transaction Create(long userId, decimal amount, string title, string description, long? sponsorRequestId = null)
            => new(userId, amount, title, description, sponsorRequestId);
    }

}
