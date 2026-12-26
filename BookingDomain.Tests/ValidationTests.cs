using BookingDomain.BookableSessions;
using BookingDomain;
using BookingDomain.Bookings;
using BookingDomain.Bookings.Events;
using SharedKernel;
using BookingDomain.Bookings.ValueObjects;
using BookingDomain.BookableSessions.ValueObjects;
using BookingDomain.BookableSessions.Entities;

namespace BookingDomain.Tests;

public class ValidationTests
{
	private static readonly DateTimeOffset Start = new(2027, 1, 1, 10, 0, 0, TimeSpan.Zero);
	private static void Error(string code, Action action) => Assert.Equal(code, Assert.Throws<DomainException>(action).Code);
	private static BookableSession Session() => BookableSession.FromScheduledSession(Guid.NewGuid(), Guid.NewGuid(), Start, Start.AddHours(1), 3, Gender.Male, 18, 70, 100, 50);
	private static Booking Booking() => Bookings.Booking.Place(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "user", 100, SessionKind.Regular, Start.AddMinutes(-30), Start, Start.AddHours(1));

	[Fact]
	public void SessionFactory_RejectsInvalidIdentifiersAndCapacity()
	{
		var id = Guid.NewGuid();
		Error("BookableSessionDomain.InvalidSessionId", () => BookableSession.FromScheduledSession(Guid.Empty, id, Start, Start.AddHours(1), 1, Gender.Male, 18, 70, 100, 50));
		Error("BookableSessionDomain.InvalidVenueId", () => BookableSession.FromScheduledSession(id, Guid.Empty, Start, Start.AddHours(1), 1, Gender.Male, 18, 70, 100, 50));
		Error("BookableSessionDomain.InvalidCapacity", () => BookableSession.FromScheduledSession(id, id, Start, Start.AddHours(1), 0, Gender.Male, 18, 70, 100, 50));
	}

	[Fact]
	public void ValueObjects_RejectInvalidRangesAndPrices()
	{
		Error("BookableSessionDomain.InvalidSessionTime", () => SessionTime.Set(default, Start));
		Error("BookableSessionDomain.InvalidSessionTime", () => SessionTime.Set(Start, default));
		Error("BookableSessionDomain.InvalidSessionTime", () => SessionTime.Set(Start, Start));
		Error("BookableSessionDomain.InvalidAdmissionPolicyAge", () => AdmissionPolicy.Set(Gender.Male, -1, 20));
		Error("BookableSessionDomain.InvalidAdmissionPolicyAge", () => AdmissionPolicy.Set(Gender.Male, 20, -1));
		Error("BookableSessionDomain.InvalidAdmissionPolicyAge", () => AdmissionPolicy.Set(Gender.Male, 21, 20));
		Error("BookableSessionDomain.InvalidPricingPolicy", () => PricingPolicy.Set(0, 50));
		Error("BookableSessionDomain.InvalidPricingPolicy", () => PricingPolicy.Set(100, 0));
	}

	[Fact]
	public void Allocate_RejectsEmptyBookingAndUser()
	{
		Error("BookableSessionDomain.InvalidBookingId", () => SeatAllocation.Allocate(Guid.Empty, "user", SessionKind.Regular, Start));
		Error("BookableSessionDomain.InvalidUserId", () => SeatAllocation.Allocate(Guid.NewGuid(), " ", SessionKind.Regular, Start));
	}

	[Fact]
	public void BookingPlace_RejectsEqualStartAndEnd()
	{
		var id = Guid.NewGuid();
		Assert.Throws<DomainException>(() => Bookings.Booking.Place(id, id, id, id, "user", 100, SessionKind.Regular, Start.AddMinutes(-1), Start, Start));
	}

	[Fact]
	public void Hold_ValidatesIdentifiersTimeAndDuplicateBooking()
	{
		var session = Session();
		Error("BookableSessionDomain.InvalidBookingId", () => session.Hold(Guid.Empty, "user", Start.AddHours(-1)));
		Error("BookableSessionDomain.InvalidUserId", () => session.Hold(Guid.NewGuid(), " ", Start.AddHours(-1)));
		Error("BookableSessionDomain.InvalidHoldTime", () => session.Hold(Guid.NewGuid(), "user", Start));
		var id = Guid.NewGuid();
		session.Hold(id, "first", Start.AddHours(-1));
		Error("BookableSessionDomain.DuplicateHoldRequest", () => session.Hold(id, "second", Start.AddHours(-1)));
	}

	[Fact]
	public void AllocationOperations_ValidateIdentifiersStatusAndTime()
	{
		var session = Session();
		var now = Start.AddHours(-1);
		Error("BookableSessionDomain.InvalidSeatId", () => session.ConfirmAllocation(Guid.Empty, now));
		Error("BookableSessionDomain.SeatNotFound", () => session.ConfirmAllocation(Guid.NewGuid(), now));
		Error("BookableSessionDomain.InvalidSeatId", () => session.ReleaseAllocation(Guid.Empty, now));
		Error("BookableSessionDomain.SeatNotFound", () => session.ReleaseAllocation(Guid.NewGuid(), now));
		var hold = session.Hold(Guid.NewGuid(), "user", now);
		Error("BookableSessionDomain.InvalidConfirmTime", () => session.ConfirmAllocation(hold.SeatId, hold.ExpiresAt));
		session.ConfirmAllocation(hold.SeatId, now);
		Error("BookableSessionDomain.InvalidConfirmStatus", () => session.ConfirmAllocation(hold.SeatId, now));
		Error("BookableSessionDomain.InvalidCancelTime", () => session.ReleaseAllocation(hold.SeatId, Start));
		session.ReleaseAllocation(hold.SeatId, now);
		Error("BookableSessionDomain.InvalidReleaseStatus", () => session.ReleaseAllocation(hold.SeatId, now));
	}

	[Fact]
	public void CapacityAndPricing_ValidateChangesWithoutMutatingOnFailure()
	{
		var session = Session();
		session.Hold(Guid.NewGuid(), "user", Start.AddHours(-1));
		Error("BookableSessionDomain.InvalidCapacity", () => session.ChangeCapacity(-1));
		Error("BookableSessionDomain.CapacityLessThanOccupiedSeats", () => session.ChangeCapacity(0));
		Error("BookableSessionDomain.InvalidPricingPolicy", () => session.ApplyPricing(0, 50));
		Assert.Equal(3, session.Capacity);
		Assert.Equal(100, session.PricingRules.RegularPrice);
	}

	[Fact]
	public void BookingPlace_RejectsInvalidFields()
	{
		var id = Guid.NewGuid(); var expires = Start.AddMinutes(-30); var end = Start.AddHours(1);
		void Check(string code, Guid booking, Guid session, Guid venue, Guid seat, string user, long price, DateTimeOffset expiry, DateTimeOffset start, DateTimeOffset finish) =>
			Error(code, () => Bookings.Booking.Place(booking, session, venue, seat, user, price, SessionKind.Regular, expiry, start, finish));
		Check("BookingDomain.InvalidBookingId", Guid.Empty, id, id, id, "u", 1, expires, Start, end);
		Check("BookingDomain.InvalidSessionId", id, Guid.Empty, id, id, "u", 1, expires, Start, end);
		Check("BookingDomain.InvalidVenueId", id, id, Guid.Empty, id, "u", 1, expires, Start, end);
		Check("BookingDomain.InvalidSeatId", id, id, id, Guid.Empty, "u", 1, expires, Start, end);
		Check("BookingDomain.InvalidUserId", id, id, id, id, " ", 1, expires, Start, end);
		Check("BookingDomain.InvalidPrice", id, id, id, id, "u", 0, expires, Start, end);
		Check("BookingDomain.InvalidHoldExpiresAt", id, id, id, id, "u", 1, default, Start, end);
		Check("BookingDomain.InvalidStartsAt", id, id, id, id, "u", 1, expires, default, end);
		Check("BookingDomain.InvalidEndsAt", id, id, id, id, "u", 1, expires, Start, default);
		Check("BookingDomain.InvalidStartsAt", id, id, id, id, "u", 1, Start.AddTicks(1), Start, end);
		Check("BookingDomain.InvalidStartsAt", id, id, id, id, "u", 1, expires, Start, Start.AddTicks(-1));
	}

	[Fact]
	public void BookingTransitions_RejectInvalidStatusAndDeadline()
	{
		var booking = Booking();
		Error("BookingDomain.InvalidPaymentId", () => booking.Confirm(Guid.Empty, Start.AddHours(-1)));
		Error("BookingDomain.HoldNotExpired", () => booking.Expire(booking.HoldExpiresAt.AddTicks(-1)));
		Error("BookingDomain.InvalidCheckInStatus", () => booking.CheckIn("code", booking.VenueId, Start));
		Error("BookingDomain.InvalidNoShowStatus", () => booking.MarkNoShow(Start.AddHours(1)));
		Error("BookingDomain.CancellationDeadlinePassed", () => booking.CancelByUser(Start.AddMinutes(-15).AddTicks(1)));
		booking.Expire(booking.HoldExpiresAt);
		Error("BookingDomain.InvalidExpireStatus", () => booking.Expire(booking.HoldExpiresAt));
		Error("BookingDomain.InvalidConfirmStatus", () => booking.Confirm(Guid.NewGuid(), Start));
		Error("BookingDomain.InvalidCancellationStatus", () => booking.CancelByVenue(Start));
	}

	[Fact]
	public void ConfirmedCancellation_AtDeadlineRequestsRefund()
	{
		var booking = Booking(); var payment = Guid.NewGuid();
		booking.Confirm(payment, Start.AddHours(-1));
		booking.CancelByUser(Start.AddMinutes(-15));
		Assert.Equal(BookingStatus.CancelledByUser, booking.Status);
		Assert.Single(booking.Events.OfType<RefundRequestedEvent>());
	}

	[Fact]
	public void OriginalFreeSeat_AtLastMinuteWindowStartIsDiscounted()
	{
		var session = Session();
		var hold = session.Hold(Guid.NewGuid(), "user", Start.AddMinutes(-20));
		Assert.Equal(SessionKind.LastMinute, hold.Kind);
		Assert.Equal(50, hold.Price);
	}

	[Fact]
	public void ExpiredRegularHoldFreesCapacityForLastMinuteSale()
	{
		var session = Session();
		var first = session.Hold(Guid.NewGuid(), "first", Start.AddHours(-2));
		session.ConfirmAllocation(first.SeatId, Start.AddHours(-2).AddMinutes(1));
		session.ReleaseAllocation(first.SeatId, Start.AddHours(-1));
		var second = session.Hold(Guid.NewGuid(), "second", Start.AddMinutes(-50));
		Assert.Equal(SessionKind.Regular, second.Kind);
		session.ExpireStaleHolds(second.ExpiresAt);
		var third = session.Hold(Guid.NewGuid(), "third", Start.AddMinutes(-20));
		Assert.Equal(SessionKind.LastMinute, third.Kind);
	}

	[Fact]
	public void Hold_PricingBoundaryAndLockedBookingPrice()
	{
		var session = Session();
		var id = Guid.NewGuid();
		var before = session.Hold(id, "first", Start.AddMinutes(-20).AddTicks(-1));
		var booking = Bookings.Booking.Place(id, before.SessionId, before.VenueId, before.SeatId, before.UserId, before.Price, before.Kind, before.ExpiresAt, before.StartsAt, before.EndsAt);
		Assert.Equal(SessionKind.Regular, before.Kind);
		Assert.Equal(100, before.Price);
		var atBoundary = session.Hold(Guid.NewGuid(), "second", Start.AddMinutes(-20));
		Assert.Equal(SessionKind.LastMinute, atBoundary.Kind);
		Assert.Equal(50, atBoundary.Price);
		booking.Confirm(Guid.NewGuid(), Start.AddMinutes(-19));
		Assert.Equal(100, booking.Price);
		Error("BookableSessionDomain.InvalidHoldTime", () => session.Hold(Guid.NewGuid(), "third", Start));
	}
}
