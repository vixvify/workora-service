using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings", table =>
        {
            table.HasCheckConstraint("ck_bookings_valid_interval", "start_at < end_at");
            table.HasCheckConstraint("ck_bookings_total_amount_nonnegative", "total_amount >= 0");
            table.HasCheckConstraint("ck_bookings_status",
                "status IN ('PendingPayment', 'Confirmed', 'Completed', 'Cancelled', 'Expired')");
            table.HasCheckConstraint("ck_bookings_pending_payment_expiry",
                "status <> 'PendingPayment' OR expires_at IS NOT NULL");
        });
        builder.ConfigureBase();

        builder.Property(booking => booking.BookingNumber).HasColumnName("booking_number").HasMaxLength(30).IsRequired();
        builder.Property(booking => booking.UserId).HasColumnName("user_id");
        builder.Property(booking => booking.SpaceId).HasColumnName("space_id");
        builder.Property(booking => booking.StartAt).HasColumnName("start_at").HasColumnType("timestamp with time zone");
        builder.Property(booking => booking.EndAt).HasColumnName("end_at").HasColumnType("timestamp with time zone");
        builder.Property(booking => booking.TotalAmount).HasColumnName("total_amount").HasPrecision(10, 2);
        builder.Property(booking => booking.Status).HasColumnName("status").HasConversion<string>()
            .HasMaxLength(30).HasDefaultValue(BookingStatus.PendingPayment).IsRequired();
        builder.Property(booking => booking.ExpiresAt).HasColumnName("expires_at").HasColumnType("timestamp with time zone");
        builder.Property(booking => booking.CancelledAt).HasColumnName("cancelled_at").HasColumnType("timestamp with time zone");

        builder.HasOne(booking => booking.User).WithMany(user => user.Bookings)
            .HasForeignKey(booking => booking.UserId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_bookings_users_user_id");
        builder.HasOne(booking => booking.Space).WithMany(space => space.Bookings)
            .HasForeignKey(booking => booking.SpaceId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_bookings_spaces_space_id");

        builder.HasIndex(booking => booking.BookingNumber).IsUnique().HasDatabaseName("ux_bookings_booking_number");
        builder.HasIndex(booking => new { booking.UserId, booking.CreatedAt }).HasDatabaseName("ix_bookings_user_id_created_at");
        builder.HasIndex(booking => new { booking.SpaceId, booking.StartAt, booking.EndAt })
            .HasDatabaseName("ix_bookings_space_id_start_at_end_at");
        builder.HasIndex(booking => booking.ExpiresAt).HasFilter("status = 'PendingPayment'")
            .HasDatabaseName("ix_bookings_pending_payment_expires_at");
    }
}
