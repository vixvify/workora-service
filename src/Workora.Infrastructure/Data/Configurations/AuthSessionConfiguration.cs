using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class AuthSessionConfiguration : IEntityTypeConfiguration<AuthSession>
{
    public void Configure(EntityTypeBuilder<AuthSession> builder)
    {
        builder.ToTable("auth_sessions");
        builder.HasKey(session => session.TokenHash).HasName("pk_auth_sessions");
        builder.Property(session => session.TokenHash).HasColumnName("token_hash").HasMaxLength(64);
        builder.Property(session => session.UserId).HasColumnName("user_id");
        builder.Property(session => session.ExpiresAt).HasColumnName("expires_at");
        builder.HasOne(session => session.User).WithMany().HasForeignKey(session => session.UserId)
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_auth_sessions_users_user_id");
        builder.HasIndex(session => session.UserId).HasDatabaseName("ix_auth_sessions_user_id");
        builder.HasIndex(session => session.ExpiresAt).HasDatabaseName("ix_auth_sessions_expires_at");
    }
}
