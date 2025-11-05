using MiniBlog.Core.Domain.Aggregates.Blogs.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Contracts.Data.Commands;

namespace MiniBlog.Core.Contracts.Posts.Commands
{
    public interface IPostCommandRepository : ICommandRepository<Post, long>
    {
    }
}
