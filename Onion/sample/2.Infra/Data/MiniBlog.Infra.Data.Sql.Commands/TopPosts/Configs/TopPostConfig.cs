using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Domain.Entities.TopPostEntities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Infra.Data.Sql.Commands.TopPosts.Configs
{
    public class TopPostConfig : IEntityTypeConfiguration<TopPost>
    {
        public void Configure(EntityTypeBuilder<TopPost> builder)
        {
            builder.ToTable("TopPosts");

            builder.HasKey(t => t.PostId);

            builder.Property(t => t.Rank)
                .IsRequired();

            builder.HasOne(t => t.Post)
                .WithMany()
                .HasForeignKey(t => t.PostId);
        }
    }

}
