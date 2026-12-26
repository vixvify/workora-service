using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class PortalPublicationConfiguration : IEntityTypeConfiguration<PortalPublication>
{
    public void Configure(EntityTypeBuilder<PortalPublication> builder)
    {
        builder.ToTable("portal_publications", t => t.HasCheckConstraint("ck_single_publication", "id = 1"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.Revision).HasColumnName("revision").IsConcurrencyToken();
        builder.Property(x => x.Content).HasColumnName("content").HasColumnType("jsonb");
    }
}
