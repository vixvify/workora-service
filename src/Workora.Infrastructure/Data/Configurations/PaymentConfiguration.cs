using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Infrastructure.Data.Configurations;

internal sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments", table =>
        {
            table.HasCheckConstraint("ck_payments_amount_nonnegative", "amount >= 0");
            table.HasCheckConstraint("ck_payments_method", "method IN ('Mock', 'PromptPay', 'CreditCard')");
            table.HasCheckConstraint("ck_payments_status", "status IN ('Pending', 'Success', 'Failed')");
        });
        builder.ConfigureBase();

        builder.Property(payment => payment.BookingId).HasColumnName("booking_id");
        builder.Property(payment => payment.Amount).HasColumnName("amount").HasPrecision(10, 2);
        builder.Property(payment => payment.Method).HasColumnName("method").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(payment => payment.Status).HasColumnName("status").HasConversion<string>()
            .HasMaxLength(30).HasDefaultValue(PaymentStatus.Pending).IsRequired();
        builder.Property(payment => payment.PaidAt).HasColumnName("paid_at").HasColumnType("timestamp with time zone");

        builder.HasOne(payment => payment.Booking).WithMany(booking => booking.Payments)
            .HasForeignKey(payment => payment.BookingId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_payments_bookings_booking_id");

        builder.HasIndex(payment => payment.BookingId).HasDatabaseName("ix_payments_booking_id");
        builder.HasIndex(payment => payment.BookingId, "SuccessfulPaymentPerBooking").IsUnique()
            .HasFilter("status = 'Success'").HasDatabaseName("ux_payments_one_success_per_booking");
    }
}
