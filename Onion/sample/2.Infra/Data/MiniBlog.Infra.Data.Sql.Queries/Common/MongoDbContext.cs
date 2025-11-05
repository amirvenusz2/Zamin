using MiniBlog.Core.RequestResponse.Posts.Queries;
using MongoDB.Driver;

namespace MiniBlog.Infra.Data.Sql.Queries.Common
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(string connectionString, string databaseName)
        {
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<PostReadModel> Posts =>
            _database.GetCollection<PostReadModel>("Posts");
    }
}
