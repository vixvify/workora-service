using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("branches", table =>
            table.HasCheckConstraint("ck_branches_open_before_close", "open_time < close_time"));
        builder.ConfigureBase();

        builder.Property(branch => branch.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(branch => branch.Description).HasColumnName("description").HasColumnType("text");
        builder.Property(branch => branch.Address).HasColumnName("address").HasColumnType("text").IsRequired();
        builder.Property(branch => branch.ImageUrl).HasColumnName("image_url").HasColumnType("text");
        builder.Property(branch => branch.ImageAlt).HasColumnName("image_alt");
        builder.Property(branch => branch.District).HasColumnName("district");
        builder.Property(branch => branch.Transit).HasColumnName("transit");
        builder.Property(branch => branch.Latitude).HasColumnName("latitude");
        builder.Property(branch => branch.Longitude).HasColumnName("longitude");
        builder.Property(branch => branch.OpenTime).HasColumnName("open_time").HasColumnType("time without time zone");
        builder.Property(branch => branch.CloseTime).HasColumnName("close_time").HasColumnType("time without time zone");
        builder.Property(branch => branch.IsActive).HasColumnName("is_active").HasDefaultValue(true);
    }
}
