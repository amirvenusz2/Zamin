using Microsoft.EntityFrameworkCore;
using MiniBlog.Core.Domain.Aggregates.AdvertisementAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.AppSettingAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.Blogs.Entities;
using MiniBlog.Core.Domain.Aggregates.CategoryAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.LanguageAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.NewestPostAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PostAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.PostRuleAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.SponsorRequestAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.TicketAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.TransactionAggregate.Entities;
using MiniBlog.Core.Domain.Aggregates.UserMediaAggregate.Entities;
using MiniBlog.Core.Domain.Entities.BlockedPostEntities.Entities;
using MiniBlog.Core.Domain.Entities.MediaEntities.Entities;
using MiniBlog.Core.Domain.Entities.TopPostEntities.Entities;
using MiniBlog.Core.Domain.Entities.UserArchiveEntities;
using MiniBlog.Core.Domain.Entities.ViewedPostEntities;
using Zamin.Extensions.Events.Outbox.Dal.EF;

namespace MiniBlog.Infra.Data.Sql.Commands.Common
{
    public class MiniblogCommandDbContext : BaseOutboxCommandDbContext
    {
        // --- User / Person ---
        public DbSet<Person> People { get; set; }
        public DbSet<UserMedia> UserMedias { get; set; }

        // --- Posts & Related ---
        public DbSet<Post> Posts { get; set; }
        public DbSet<NewestPost> NewestPosts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<SponsorRequest> SponsorRequests { get; set; }
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<ViewedPost> ViewedPosts { get; set; }
        public DbSet<UserArchive> UserArchives { get; set; }
        public DbSet<BlockedPost> BlockedPosts { get; set; }
        public DbSet<TopPost> TopPosts { get; set; }
        public DbSet<PostRule> PostRules { get; set; }
        public DbSet<Media> MediaFiles { get; set; }

        // --- Support / Ticketing ---
        public DbSet<Ticket> Tickets { get; set; }

        // --- Financial ---
        public DbSet<Transaction> FinancialTransactions { get; set; }

        // --- Settings ---
        public DbSet<AppSetting> Settings { get; set; }

        // --- Constructor ---
        public MiniblogCommandDbContext(DbContextOptions<MiniblogCommandDbContext> options)
            : base(options)
        {
        }

        // --- Configuration ---
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // اعمال همه تنظیمات Fluent API به صورت خودکار از اسمبلی جاری
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MiniblogCommandDbContext).Assembly);
        }
    }
}
