using Microsoft.EntityFrameworkCore;

namespace oocak_aspnet.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // The DbSet represents the table in the database
    public DbSet<Like> Likes { get; set; }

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
    }
}

// The C# class representing the table
public class Like
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public int LikesCount { get; set; }
}