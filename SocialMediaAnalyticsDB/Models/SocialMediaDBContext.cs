using System;
using System.Data.Entity;

namespace SocialMediaAnalyticsDB.Models
{
    public class SocialMediaContext : DbContext
    {
        public SocialMediaContext() : base("SocialMediaConnection")
        {
            Database.SetInitializer(
          new DropCreateDatabaseIfModelChanges<SocialMediaContext>());
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Post> Posts { get; set; }

        public DbSet<Like> Likes { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<Share> Shares { get; set; }
    }
}