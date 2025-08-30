using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YouTubeClone.Models;

namespace YouTubeClone.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Video> Videos { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<View> Views { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Video>(entity =>
            {
                entity.HasOne(v => v.User)
                .WithMany(u => u.Videos)
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(v => v.Likes)
                .WithOne(l => l.Video)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(v => v.Comments)
                .WithOne(c => c.Video)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(v => v.Views)
                .WithOne(vi => vi.Video)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Like>(entity =>
            {
                entity.HasOne(l => l.User)
                .WithMany(u => u.Likes)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(l => l.Video)
                .WithMany(v => v.Likes)
                .HasForeignKey(l => l.VideoId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Comment>(entity =>
            {
                entity.HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.Video)
                .WithMany(v => v.Comments)
                .HasForeignKey(c => c.VideoId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<View>(entity =>
            {
                entity.HasOne(vi => vi.User)
                .WithMany(u => u.Views)
                .HasForeignKey(vi => vi.UserId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(vi => vi.Video)
                .WithMany(v => v.Views)
                .HasForeignKey(vi => vi.VideoId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Subscription>(entity =>
            {
                entity.HasOne(s => s.Subscriber)
                .WithMany(u => u.SubscribedTos)
                .HasForeignKey(s => s.SubscriberId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.SubscribedTo)
                .WithMany(u => u.Subscribers)
                .HasForeignKey(s =>s.SubscribedToId)
                .OnDelete(DeleteBehavior.Restrict);
            });
            base.OnModelCreating(builder);
        }

    }
}
