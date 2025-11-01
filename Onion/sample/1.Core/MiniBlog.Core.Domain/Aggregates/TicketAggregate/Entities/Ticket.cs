using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Aggregates.TicketAggregate.Entities
{
    // Domain/Entities/Ticket.cs
    public class Ticket : AggregateRoot
    {
        public long? ParentId { get; private set; }
        public long SenderUserId { get; private set; }
        public long? ReceiverUserId { get; private set; }
        public string Title { get; private set; }
        public string Message { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Person SenderUser { get; set; }
        public Person? ReceiverUser { get; set; }
        public Ticket? Parent { get; private set; }
        public ICollection<Ticket> Replies { get; private set; } = new List<Ticket>();

        private Ticket() { }

        public Ticket(long senderUserId, string title, string message, long? receiverUserId = null, long? parentId = null)
        {
            SenderUserId = senderUserId;
            Title = title;
            Message = message;
            ReceiverUserId = receiverUserId;
            ParentId = parentId;
            CreatedAt = DateTime.UtcNow;
        }

        public static Ticket Create(long senderUserId, string title, string message, long? receiverUserId = null, long? parentId = null)
            => new(senderUserId, title, message, receiverUserId, parentId);
    }

}
