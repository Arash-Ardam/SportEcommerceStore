using BookingDomain.BookableSessions;
using BookingDomain;
using BookingDomain.Bookings;
using BookingDomain.Bookings.Events;
using SharedKernel;
using BookingDomain.BookableSessions.ValueObjects;
using BookingDomain.Bookings.ValueObjects;

namespace BookingDomain.Tests;

public class BookingDomainTests
{
    private static readonly DateTimeOffset Start = new(2027, 1, 1, 10, 0, 0, TimeSpan.Zero);
    private static BookableSession Session(int capacity = 2) => BookableSession.FromScheduledSession(
        Guid.NewGuid(), Guid.NewGuid(), Start, Start.AddHours(1), capacity, Gender.Male, 18, 70, 100, 50);

    private static Booking CreateBooking(HoldResult hold, Guid id) => Booking.Place(id, hold.SessionId,
        hold.VenueId, hold.SeatId, hold.UserId, hold.Price, hold.Kind, hold.ExpiresAt, hold.StartsAt, hold.EndsAt);

    [Fact]
    public void Hold_RespectsCapacityAndPreservesCapacityLimit()
    {
        var session = Session(1);
        session.Hold(Guid.NewGuid(), "one", Start.AddHours(-1));
        Assert.Equal(1, session.Capacity);
        Assert.Throws<DomainException>(() => session.Hold(Guid.NewGuid(), "two", Start.AddHours(-1)));
    }

    [Fact]
    public void Hold_ExpiresAtStartWhenLessThanTwentyMinutesRemain()
    {
        var hold = Session().Hold(Guid.NewGuid(), "one", Start.AddMinutes(-5));
        Assert.Equal(Start, hold.ExpiresAt);
    }

    [Fact]
    public void Hold_RejectsSecondActiveAllocationForSameUser()
    {
        var session = Session();
        session.Hold(Guid.NewGuid(), "user", Start.AddHours(-1));
        Assert.Throws<DomainException>(() => session.Hold(Guid.NewGuid(), " user ", Start.AddHours(-1)));
    }

    [Fact]
    public void Expire_ReleasesOnlyExpiredHoldsAndIsRepeatable()
    {
        var session = Session();
        var id = Guid.NewGuid();
        var hold = session.Hold(id, "one", Start.AddHours(-1));
        Assert.Empty(session.ExpireStaleHolds(hold.ExpiresAt.AddTicks(-1)));
        Assert.Equal(new[] { id }, session.ExpireStaleHolds(hold.ExpiresAt));
        Assert.Empty(session.ExpireStaleHolds(hold.ExpiresAt));
        Assert.Equal(SeatStatus.Cancelled, session.Allocations.Single().Status);
    }

	[Fact]
	public void EarlyCancellationBecomesLastMinuteAtWindowStart()
	{
		var session = Session(1);
		var hold = session.Hold(Guid.NewGuid(), "first", Start.AddHours(-2));
		session.ConfirmAllocation(hold.SeatId, Start.AddHours(-2).AddMinutes(1));
		session.ReleaseAllocation(hold.SeatId, Start.AddHours(-1));
		var next = session.Hold(Guid.NewGuid(), "second", Start.AddMinutes(-20));
		Assert.Equal(SessionKind.LastMinute, next.Kind);
		Assert.Equal(50, next.Price);
	}


	[Fact]
    public void LastMinutesCancellationBecomesLastMinuteAtWindowStart()
    {
        var session = Session(1);
        var hold = session.Hold(Guid.NewGuid(), "first", Start.AddHours(-2));
        session.ConfirmAllocation(hold.SeatId, Start.AddHours(-2).AddMinutes(1));
        session.ReleaseAllocation(hold.SeatId, Start.AddMinutes(-19));
        var next = session.Hold(Guid.NewGuid(), "second", Start.AddMinutes(-15));
        Assert.Equal(SessionKind.LastMinute, next.Kind);
        Assert.Equal(50, next.Price);
    }

    [Fact]
    public void Booking_UsesHoldIdentityAndLocksPrice()
    {
        var session = Session();
        var id = Guid.NewGuid();
        var hold = session.Hold(id, "one", Start.AddHours(-1));
        var booking = CreateBooking(hold, id);
        session.ApplyPricing(200, 80);
        Assert.Equal(id, booking.Id);
        Assert.Equal(hold.SeatId, booking.SeatId);
        Assert.Equal(100, booking.Price);
    }

    [Fact]
    public void LatePaymentExpiresBookingAndRequestsRefund()
    {
        var id = Guid.NewGuid();
        var hold = Session().Hold(id, "one", Start.AddHours(-1));
        var booking = CreateBooking(hold, id);
        booking.Confirm(Guid.NewGuid(), hold.ExpiresAt);
        Assert.Equal(BookingStatus.Expired, booking.Status);
        Assert.Single(booking.Events.OfType<RefundRequestedEvent>());
    }

    [Fact]
    public void CheckIn_EnforcesCodeVenueAndSessionTime()
    {
        var id = Guid.NewGuid();
        var hold = Session().Hold(id, "one", Start.AddHours(-1));
        var booking = CreateBooking(hold, id);
        booking.Confirm(Guid.NewGuid(), Start.AddMinutes(-50));
        var code = booking.TrackingCode!.Value!;
        Assert.Throws<DomainException>(() => booking.CheckIn("wrong", hold.VenueId, Start));
        Assert.Throws<DomainException>(() => booking.CheckIn(code, Guid.NewGuid(), Start));
        Assert.Throws<DomainException>(() => booking.CheckIn(code, hold.VenueId, Start.AddTicks(-1)));
        Assert.Throws<DomainException>(() => booking.CheckIn(code, hold.VenueId, hold.EndsAt));
        booking.CheckIn(code, hold.VenueId, Start);
        Assert.Equal(BookingStatus.CheckedIn, booking.Status);
        Assert.Throws<DomainException>(() => booking.CheckIn(code, hold.VenueId, Start));
    }

    [Fact]
    public void NoShow_IsAllowedOnlyAfterSessionEnds()
    {
        var id = Guid.NewGuid();
        var hold = Session().Hold(id, "one", Start.AddHours(-1));
        var booking = CreateBooking(hold, id);
        booking.Confirm(Guid.NewGuid(), Start.AddMinutes(-50));
        Assert.Throws<DomainException>(() => booking.MarkNoShow(hold.EndsAt.AddTicks(-1)));
        booking.MarkNoShow(hold.EndsAt);
        Assert.Equal(BookingStatus.NoShow, booking.Status);
    }
}
