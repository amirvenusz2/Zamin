using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Domain.Entities.BlockedPostEntities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Infra.Data.Sql.Commands.BlockedPosts.Configs
{
    public class BlockedPostConfig : IEntityTypeConfiguration<BlockedPost>
    {
        public void Configure(EntityTypeBuilder<BlockedPost> builder)
        {
            builder.ToTable("BlockedPosts");

            builder.HasKey(b => b.PostId);

            builder.Property(b => b.Reason)
                .HasMaxLength(250);

            builder.Property(b => b.BlockedAt)
                .IsRequired();

            builder.HasOne(b => b.Post)
                .WithMany()
                .HasForeignKey(b => b.PostId);
        }
    }

}
