using MiniBlog.Core.RequestResponse.Posts.Queries;
using MongoDB.Driver;

namespace MiniBlog.Core.ApplicationService.Posts.PostRepository
{
    public class PostQueryRepository
    {
        private readonly IMongoCollection<PostReadModel> _posts;

        public PostQueryRepository(IMongoDatabase database)
        {
            _posts = database.GetCollection<PostReadModel>("Posts");
        }

        public async Task<PostReadModel?> GetByIdAsync(string id)
        {
            return await _posts.Find(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<PostReadModel>> GetAllAsync()
        {
            return await _posts.Find(_ => true).ToListAsync();
        }
    }
}
