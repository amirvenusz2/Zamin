using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using Zamin.Infra.Data.Sql.Commands.Extensions;

namespace MiniBlog.Infra.Data.Sql.Commands.People.Configs
{
    public class UserConfig : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.UserName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.AddRowVersionShadowProperty();

            // Relationships
            builder.HasMany(x => x.Posts)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //builder.HasMany(x => x.UserMedias)
            //    .WithOne(x => x.User)
            //    .HasForeignKey(x => x.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder.HasMany(x => x.SponsorRequests)
            //    .WithOne(x => x.SponsorUser)
            //    .HasForeignKey(x => x.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder.HasMany(x => x.FinancialTransactions)
            //    .WithOne(x => x.User)
            //    .HasForeignKey(x => x.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder.HasMany(x => x.Tickets)
            //    .WithOne(x => x.User)
            //    .HasForeignKey(x => x.UserId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //builder.HasMany(x => x.ViewedPosts)
            //    .WithOne(x => x.User)
            //    .HasForeignKey(x => x.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder.HasMany(x => x.UserArchives)
            //    .WithOne(x => x.User)
            //    .HasForeignKey(x => x.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
