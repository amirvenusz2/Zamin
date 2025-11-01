using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Domain.Aggregates.AppSettingAggregate.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBlog.Infra.Data.Sql.Commands.AppSettings.Configs
{
    // Infrastructure/Configurations/AppSettingConfig.cs
    public class AppSettingConfig : IEntityTypeConfiguration<AppSetting>
    {
        public void Configure(EntityTypeBuilder<AppSetting> builder)
        {
            builder.ToTable("AppSettings");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Key).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Value).IsRequired().HasMaxLength(1000);
        }
    }

}
