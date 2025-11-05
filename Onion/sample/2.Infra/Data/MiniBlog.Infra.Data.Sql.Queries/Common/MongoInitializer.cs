using MiniBlog.Core.RequestResponse.Posts.Queries;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Infra.Data.Sql.Queries.Common
{
    public static class MongoInitializer
    {
        public static async Task InitializeAsync(IMongoDatabase database)
        {
            var collection = database.GetCollection<PostReadModel>("Posts");
            var indexKeys = Builders<PostReadModel>.IndexKeys.Ascending(p => p.CreatedAt);
            await collection.Indexes.CreateOneAsync(new CreateIndexModel<PostReadModel>(indexKeys));
        }
    }

}
