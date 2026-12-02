using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using oocak_aspnet.Models;

namespace oocak_aspnet.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("comments");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Content)
            .HasColumnName("content")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(e => e.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(e => e.BlogId)
            .HasColumnName("blog_id")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(e => e.LikeCount)
            .HasColumnName("like_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("GETUTCDATE()")
            .IsRequired();
    }
}