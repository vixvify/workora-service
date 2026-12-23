using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class GoogleAuthTransactionConfiguration : IEntityTypeConfiguration<GoogleAuthTransaction>
{
    public void Configure(EntityTypeBuilder<GoogleAuthTransaction> builder)
    {
        builder.ToTable("google_auth_transactions");
        builder.HasKey(value => value.TokenHash).HasName("pk_google_auth_transactions");
        builder.Property(value => value.TokenHash).HasColumnName("token_hash").HasMaxLength(64);
        builder.Property(value => value.StateHash).HasColumnName("state_hash").HasMaxLength(64);
        builder.Property(value => value.CodeVerifier).HasColumnName("code_verifier").HasMaxLength(128);
        builder.Property(value => value.Nonce).HasColumnName("nonce").HasMaxLength(128);
        builder.Property(value => value.RedirectUri).HasColumnName("redirect_uri").HasMaxLength(2048);
        builder.Property(value => value.ExpiresAt).HasColumnName("expires_at");
        builder.HasIndex(value => value.ExpiresAt).HasDatabaseName("ix_google_auth_transactions_expires_at");
    }
}
