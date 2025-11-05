using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Core.RequestResponse.Posts.Queries;
        public class PostReadModel
        {
            [BsonId]
            [BsonRepresentation(BsonType.String)]
            public string Id { get; set; } = Guid.NewGuid().ToString();

            public string Title { get; set; } = string.Empty;
            public string Content { get; set; } = string.Empty;
            public Guid UserId { get; set; }
            public Guid CategoryId { get; set; }
            public Guid LanguageId { get; set; }
            public string PostType { get; set; } = string.Empty;
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }
   
