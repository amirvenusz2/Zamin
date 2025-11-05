using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.RequestResponse.Commands;

namespace MiniBlog.Core.RequestResponse.Posts.Commands.Create
{
    public class CreatePostCommand : ICommand<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public long UserId { get; set; }
        public long CategoryId { get; set; }
        public long LanguageId { get; set; }
        public int Type { get; set; }
    }
}
