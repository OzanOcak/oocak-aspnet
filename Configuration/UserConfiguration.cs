using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using oocak_aspnet.Models;

namespace oocak_aspnet.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Username)
            .HasColumnName("username")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(e => e.Email)
            .HasColumnName("email")
            .HasMaxLength(255)
            .IsRequired();
            
        // Adds a unique constraint on the email column
        builder.HasIndex(e => e.Email).IsUnique();

        builder.Property(e => e.Password)
            .HasColumnName("password")
            .HasMaxLength(255); // Nullable, so no IsRequired()

        builder.Property(e => e.Role)
            .HasColumnName("role")
            .HasMaxLength(10)
            .HasDefaultValue("user")
            .IsRequired();
    }
}