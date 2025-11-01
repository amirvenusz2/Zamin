using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Domain.Entities.UserArchiveEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Infra.Data.Sql.Commands.UserArchives.Configs
{
    public class UserArchiveConfig : IEntityTypeConfiguration<UserArchive>
    {
        public void Configure(EntityTypeBuilder<UserArchive> builder)
        {
            builder.ToTable("UserArchives");

            builder.HasKey(a => new { a.UserId, a.PostId });

            builder.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Post)
                .WithMany()
                .HasForeignKey(a => a.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
