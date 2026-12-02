using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Models;

namespace oocak_aspnet.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // The DbSet represents the table in the database
    public DbSet<Like> Likes { get; set; }
    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // This tells EF Core exactly how to build the 'likes' table
        modelBuilder.Entity<Like>(entity =>
        {
            entity.ToTable("likes"); // Table name
            
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Slug)
                .HasColumnName("slug")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.LikesCount)
                .HasColumnName("likes_count")
                .HasDefaultValue(0)
                .IsRequired();
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.ToTable("comments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Content).HasColumnName("content").HasMaxLength(255).IsRequired();
            entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
            entity.Property(e => e.BlogId).HasColumnName("blog_id").HasMaxLength(255).IsRequired();
            entity.Property(e => e.LikeCount).HasColumnName("like_count").HasDefaultValue(0).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("GETUTCDATE()").IsRequired();
        });
    }
}
