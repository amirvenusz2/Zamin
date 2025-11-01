using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Infra.Data.Sql.Commands.SponsorRequests.Configs
{
    public class SponsorRequestConfig : IEntityTypeConfiguration<SponsorRequest>
    {
        public void Configure(EntityTypeBuilder<SponsorRequest> builder)
        {
            builder.ToTable("SponsorRequests");

            builder.Property(s => s.OfferedAmount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(s => s.Status).IsRequired();

            builder.HasOne(s => s.SponsorUser)
                .WithMany()
                .HasForeignKey(s => s.SponsorUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Post)
                .WithMany()
                .HasForeignKey(s => s.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
