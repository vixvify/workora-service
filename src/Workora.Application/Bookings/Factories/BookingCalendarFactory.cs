using System.Globalization;
using System.Text;
using Workora.Application.Bookings.Contracts;

namespace Workora.Application.Bookings.Factories;

internal static class BookingCalendarFactory
{
    internal static byte[] Create(BookingSnapshot booking, DateTime now)
    {
        var calendar = new StringBuilder();
        WriteLine(calendar, "BEGIN:VCALENDAR");
        WriteLine(calendar, "VERSION:2.0");
        WriteLine(calendar, "PRODID:-//Workora//Booking//TH");
        WriteLine(calendar, "BEGIN:VEVENT");
        WriteLine(calendar, $"UID:{booking.Id:D}@workora");
        WriteLine(calendar, $"DTSTAMP:{Timestamp(now)}");
        WriteLine(calendar, $"DTSTART:{Timestamp(booking.StartAt)}");
        WriteLine(calendar, $"DTEND:{Timestamp(booking.EndAt)}");
        WriteLine(calendar, $"SUMMARY:Workora - {Escape(booking.SpaceName)}");
        WriteLine(calendar, $"LOCATION:{Escape(booking.BranchName)}");
        WriteLine(calendar, $"DESCRIPTION:เลขที่การจอง {Escape(booking.BookingNumber)}");
        WriteLine(calendar, "STATUS:CONFIRMED");
        WriteLine(calendar, "END:VEVENT");
        WriteLine(calendar, "END:VCALENDAR");
        return Encoding.UTF8.GetBytes(calendar.ToString());
    }

    private static string Timestamp(DateTime utc) =>
        utc.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);

    private static string Escape(string text) =>
        text.Replace("\\", "\\\\").ReplaceLineEndings("\\n").Replace(",", "\\,").Replace(";", "\\;");

    private static void WriteLine(StringBuilder output, string line)
    {
        var bytes = 0;
        foreach (var rune in line.EnumerateRunes())
        {
            if (bytes + rune.Utf8SequenceLength > 75)
            {
                output.Append("\r\n ");
                bytes = 1;
            }
            output.Append(rune);
            bytes += rune.Utf8SequenceLength;
        }
        output.Append("\r\n");
    }
}
