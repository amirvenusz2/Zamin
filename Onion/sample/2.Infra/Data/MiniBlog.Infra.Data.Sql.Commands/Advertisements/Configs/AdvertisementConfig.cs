using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Domain.Aggregates.AdvertisementAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Infra.Data.Sql.Commands.Advertisements.Configs
{
    public class AdvertisementConfig : IEntityTypeConfiguration<Advertisement>
    {
        public void Configure(EntityTypeBuilder<Advertisement> builder)
        {
            builder.ToTable("Advertisements");

            builder.Property(a => a.MediaUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(a => a.Budget)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(a => a.SponsorUser)
                .WithMany()
                .HasForeignKey(a => a.SponsorUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Post)
                .WithMany()
                .HasForeignKey(a => a.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
