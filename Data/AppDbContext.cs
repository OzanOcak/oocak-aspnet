using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Models;

namespace oocak_aspnet.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // The DbSet represents the table in the database
    public DbSet<Like> Likes { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Token> Tokens { get; set; } 
    public DbSet<OAuthIdentity> OAuthIdentities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // This single line tells EF Core to look for all 
        // IEntityTypeConfiguration files in the project and apply them!
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
