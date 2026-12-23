using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class SpaceConfiguration : IEntityTypeConfiguration<Space>
{
    public void Configure(EntityTypeBuilder<Space> builder)
    {
        builder.ToTable("spaces", table =>
        {
            table.HasCheckConstraint("ck_spaces_capacity_positive", "capacity > 0");
            table.HasCheckConstraint("ck_spaces_hourly_rate_nonnegative", "hourly_rate >= 0");
            table.HasCheckConstraint("ck_spaces_type", "type IN ('HotDesk', 'MeetingRoom', 'PrivateOffice')");
            table.HasCheckConstraint("ck_spaces_status", "status IN ('Active', 'Maintenance', 'Inactive')");
        });
        builder.ConfigureBase();

        builder.Property(space => space.BranchId).HasColumnName("branch_id");
        builder.Property(space => space.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(space => space.Description).HasColumnName("description").HasColumnType("text");
        builder.Property(space => space.Type).HasColumnName("type").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(space => space.Floor).HasColumnName("floor");
        builder.Property(space => space.Capacity).HasColumnName("capacity");
        builder.Property(space => space.HourlyRate).HasColumnName("hourly_rate").HasPrecision(10, 2);
        builder.Property(space => space.ImageUrl).HasColumnName("image_url").HasColumnType("text");
        builder.Property(space => space.ImageAlt).HasColumnName("image_alt");
        builder.Property(space => space.Amenities).HasColumnName("amenities").HasDefaultValueSql("ARRAY[]::text[]");
        builder.Property(space => space.Status).HasColumnName("status").HasConversion<string>()
            .HasMaxLength(30).HasDefaultValue(SpaceStatus.Active).IsRequired();

        builder.HasOne(space => space.Branch).WithMany(branch => branch.Spaces)
            .HasForeignKey(space => space.BranchId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_spaces_branches_branch_id");

        builder.HasIndex(space => new { space.BranchId, space.Name }).IsUnique()
            .HasDatabaseName("ux_spaces_branch_id_name");
        builder.HasIndex(space => new { space.BranchId, space.Type, space.Status })
            .HasDatabaseName("ix_spaces_branch_id_type_status");
    }
}
