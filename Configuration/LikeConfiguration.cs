using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using oocak_aspnet.Models;

namespace oocak_aspnet.Configurations;

public class LikeConfiguration : IEntityTypeConfiguration<Like>
{
    public void Configure(EntityTypeBuilder<Like> builder)
    {
        builder.ToTable("likes");
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Slug)
            .HasColumnName("slug")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(e => e.LikesCount)
            .HasColumnName("likes_count")
            .HasDefaultValue(0)
            .IsRequired();
    }
}