using Microsoft.Extensions.Logging;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Events;
using MiniBlog.Core.RequestResponse.Posts.Queries;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Contracts.ApplicationServices.Events;

namespace MiniBlog.Core.ApplicationService.Posts.Events
{
    public class PostCreatedHandler : IDomainEventHandler<PostCreated>
    {
        private readonly ILogger<PostCreatedHandler> _logger;
        private readonly IMongoDatabase _mongoDb;

        public PostCreatedHandler(ILogger<PostCreatedHandler> logger, IMongoClient mongoClient)
        {
            _logger = logger;
            _mongoDb = mongoClient.GetDatabase("MiniBlogQueryDb");
        }

        public async Task Handle(PostCreated @event)
        {
            try
            {
                var collection = _mongoDb.GetCollection<PostReadModel>("Posts");

                var postDoc = new PostReadModel
                {
                    Id = @event.BusinessId.ToString(),
                    Title = @event.Title,
                    Content = @event.Content,
                    UserId = @event.UserId,
                    CategoryId = @event.CategoryId,
                    LanguageId = @event.LanguageId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                await collection.InsertOneAsync(postDoc);

                _logger.LogInformation("Inserted Post {PostId} into MongoDB after PostCreated event.", @event.BusinessId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inserting Post {PostId} into MongoDB.", @event.BusinessId);
                throw;
            }
        }
    }
}
