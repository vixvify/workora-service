using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Catalog.Services;
using Workora.Application.Common.Errors;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Tests.Catalog;

public sealed class SpaceServiceTests
{
    private static readonly DateOnly Day = new(2027, 1, 2);
    private readonly SpaceStub spaces = new();

    [Fact]
    public async Task AvailabilityUsesFullHoursInBangkokAndHalfOpenBookingIntervals()
    {
        var slots = await new SpaceService(spaces, new Clock()).GetAvailabilityAsync(spaces.Space.Id, Day, default);

        Assert.Equal([10, 11, 12, 13, 14, 15], slots.Select(slot => slot.Hour));
        Assert.Equal(["elapsed", "available", "booked", "available", "available", "available"],
            slots.Select(slot => slot.Status));
        Assert.Equal(new DateTime(2027, 1, 1, 17, 0, 0, DateTimeKind.Utc), spaces.From);
        Assert.Equal(spaces.From.AddDays(1), spaces.Until);
    }

    [Theory]
    [InlineData(null, 1, 11)]
    [InlineData(null, 3, 13)]
    [InlineData(11, 2, null)]
    [InlineData(13, 3, 13)]
    [InlineData(14, 3, null)]
    [InlineData(10, 1, null)]
    public async Task SearchRequiresConsecutiveHoursAndHonorsExplicitStart(int? start, int duration, int? expected)
    {
        var query = new SpaceSearch(null, null, null, start, null, null, duration);
        var result = await new SpaceService(spaces, new Clock()).SearchSpacesAsync(query, default);

        if (expected is null)
        {
            Assert.Empty(result);
            return;
        }

        var match = Assert.Single(result);
        Assert.Equal(expected, match.MatchingStartHour);
        Assert.Equal(251, match.HourlyPrice);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public async Task InvalidDurationReturnsValidationErrorBeforeDataAccess(int hours)
    {
        var query = new SpaceSearch(null, null, Day, null, null, null, hours);
        var error = await Assert.ThrowsAsync<ModuleException>(() =>
            new SpaceService(spaces, new Clock()).SearchSpacesAsync(query, default));

        Assert.Equal(ErrorKind.InvalidInput, error.Kind);
        Assert.Equal("VALIDATION_ERROR", error.Code);
        Assert.False(spaces.Listed);
    }

    private sealed class Clock : TimeProvider
    {
        // 10:15 Bangkok
        public override DateTimeOffset GetUtcNow() => new(2027, 1, 2, 3, 15, 0, TimeSpan.Zero);
    }

    private sealed class SpaceStub : ISpaceRepository
    {
        public DateTime From { get; private set; }
        public DateTime Until { get; private set; }
        public bool Listed { get; private set; }
        public Space Space { get; } = new()
        {
            Id = Guid.NewGuid(), Name = "Studio", Type = SpaceType.MeetingRoom, HourlyRate = 250.25m,
            Branch = new Branch
            {
                Name = "Studio branch", Address = "Bangkok", OpenTime = new(9, 30), CloseTime = new(16, 30)
            }
        };

        public Task<Space[]> ListSpacesAsync(SpaceSearch search, CancellationToken ct)
        {
            Listed = true;
            return Task.FromResult<Space[]>([Space]);
        }

        public Task<Space?> FindSpaceAsync(Guid id, CancellationToken ct) =>
            Task.FromResult(id == Space.Id ? Space : null);

        public Task<BookingWindow[]> ListBlockingWindowsAsync(Guid[] ids, DateTime from, DateTime until,
            DateTime now, CancellationToken ct)
        {
            From = from;
            Until = until;
            var noon = new DateTime(2027, 1, 2, 5, 0, 0, DateTimeKind.Utc);
            return Task.FromResult<BookingWindow[]>([new(Space.Id, noon, noon.AddHours(1))]);
        }
    }
}
