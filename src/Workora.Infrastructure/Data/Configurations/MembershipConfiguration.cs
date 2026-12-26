using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("memberships", t =>
        {
            t.HasCheckConstraint("ck_membership_term", "starts_on < ends_before");
            t.HasCheckConstraint("ck_membership_values", "amount_paid >= 0 AND meeting_hours >= 0 AND (desk_days IS NULL OR desk_days > 0)");
        });
        builder.ConfigureBase();
        builder.Property(x => x.UserId).HasColumnName("user_id");
        builder.Property(x => x.BranchId).HasColumnName("branch_id");
        builder.Property(x => x.PlanId).HasColumnName("plan_id").HasMaxLength(128);
        builder.Property(x => x.PlanName).HasColumnName("plan_name").HasMaxLength(150);
        builder.Property(x => x.StartsOn).HasColumnName("starts_on");
        builder.Property(x => x.EndsBefore).HasColumnName("ends_before");
        builder.Property(x => x.DeskDays).HasColumnName("desk_days");
        builder.Property(x => x.MeetingHours).HasColumnName("meeting_hours");
        builder.Property(x => x.AmountPaid).HasColumnName("amount_paid");
        builder.Property(x => x.PaymentMethod).HasColumnName("payment_method").HasConversion<string>();
        builder.Property(x => x.UsageVersion).HasColumnName("usage_version").IsConcurrencyToken();
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.UserId, x.EndsBefore });
    }
}
