using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Events;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.TicketAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.TransactionAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.UserMediaAggregate.Entities;
using MiniBlog.Core.Domain.Common.Helper;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities
{
    public class Person : AggregateRoot
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; private set; }
        public string Email { get; private set; }
        public string Balance { get; set; }

        private List<Post> _posts = new();
        public IReadOnlyList<Post> Posts => _posts;
        private readonly List<UserMedia> _medias = new();
        public IReadOnlyCollection<UserMedia> Medias => _medias.AsReadOnly();

        private readonly List<Transaction> _transactions = new();
        public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

        private readonly List<Ticket> _tickets = new();
        public IReadOnlyCollection<Ticket> Tickets => _tickets.AsReadOnly();

        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }

        public static Person Create(string userName, string email)
            => new(userName, email);
        private Person() { }
        public void AddMedia(string path) => _medias.Add(new UserMedia(Id, path));
        public void AddTransaction(decimal amount, string title, string desc, long? sponsorRequestId = null)
            => _transactions.Add(new Transaction(Id, amount, title, desc, sponsorRequestId));
        public void AddTicket(string title, string message, long? receiverId = null, long? parentId = null)
            => _tickets.Add(new Ticket(Id, title, message, receiverId, parentId));
        public Person(string userName, string email)
        {
            UserName = userName;
            Email = email;
           // Balance = CryptoHelper.EncryptString("0.00", "@z2300979438");
            AddEvent(new PersonCreated(BusinessId.Value, UserName, Email));
        }

        public void Update(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
            AddEvent(new PersonUpdated(BusinessId.Value, FirstName, LastName));
        }
       

        public void UpdateBalance(string newBalance)
        {
            // var current = GetDecryptedBalance(key);
            // var updated = current + delta;
            // Balance = CryptoHelper.EncryptString(updated.ToString("F2"), key);
            Balance = newBalance;
        }


       
    }
}
