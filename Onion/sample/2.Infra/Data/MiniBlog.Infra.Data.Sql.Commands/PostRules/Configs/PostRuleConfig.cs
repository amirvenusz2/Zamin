using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniBlog.Core.Domain.Aggregates.PostRuleAggregate.Entities;

namespace MiniBlog.Infra.Data.Sql.Commands.PostRules.Configs
{
    // Infrastructure/Configurations/PostRuleConfig.cs
    public class PostRuleConfig : IEntityTypeConfiguration<PostRule>
    {
        public void Configure(EntityTypeBuilder<PostRule> builder)
        {
            builder.ToTable("PostRules");

            builder.HasKey(pr => pr.Id);

            builder.Property(pr => pr.ViewerSharePercent).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(pr => pr.OwnerSharePercent).IsRequired().HasColumnType("decimal(5,2)");

            builder.HasOne(pr => pr.Post)
                   .WithOne()
                   .HasForeignKey<PostRule>(pr => pr.PostId);
        }
    }

}
