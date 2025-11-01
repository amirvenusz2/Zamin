using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Domain.Entities.ViewedPostEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Infra.Data.Sql.Commands.ViewedPosts.Configs
{
    public class ViewedPostConfig : IEntityTypeConfiguration<ViewedPost>
    {
        public void Configure(EntityTypeBuilder<ViewedPost> builder)
        {
            builder.ToTable("ViewedPosts");

            builder.HasKey(v => new { v.UserId, v.PostId });

            builder.HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(v => v.Post)
                .WithMany()
                .HasForeignKey(v => v.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(v => v.ViewedAt).IsRequired();
        }
    }

}
