using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", table =>
            table.HasCheckConstraint("ck_users_role", "role IN ('Customer', 'Admin')"));
        builder.ConfigureBase();

        builder.Property(user => user.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
        builder.Property(user => user.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
        builder.Property(user => user.Email).HasColumnName("email").HasMaxLength(255)
            .UseCollation("email_case_insensitive").IsRequired();
        builder.Property(user => user.PasswordHash).HasColumnName("password_hash").HasColumnType("text");
        builder.Property(user => user.GoogleSubject).HasColumnName("google_subject").HasMaxLength(255);
        builder.HasIndex(user => user.GoogleSubject).IsUnique().HasDatabaseName("ux_users_google_subject");
        builder.Property(user => user.Role).HasColumnName("role").HasConversion<string>()
            .HasMaxLength(30).HasDefaultValue(UserRole.Customer).IsRequired();
        builder.Property(user => user.IsActive).HasColumnName("is_active").HasDefaultValue(true);

        builder.HasIndex(user => user.Email).IsUnique().HasDatabaseName("ux_users_email");
    }
}
