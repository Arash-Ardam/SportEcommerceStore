
using BookingDomain.BookableSessions.Entities;
using BookingDomain.BookableSessions.Events;
using BookingDomain.BookableSessions.ValueObjects;
using SharedKernel;

namespace BookingDomain.BookableSessions;

public class BookableSession : AggregateRoot<Guid>
{
	public Guid VenueId { get; private set; }

	public SessionTime Time { get; private set; }

	public int Capacity { get; private set; }

	public AdmissionPolicy AdmissionRules { get; private set; }

	public PricingPolicy PricingRules { get; private set; }

	public SessionStatus Status { get; private set; }

	private readonly List<SeatAllocation> _allocations = [];
	public IReadOnlyList<SeatAllocation> Allocations => _allocations;

	private BookableSession() { }

	public static BookableSession FromScheduledSession(
		Guid sessionId,
		Guid VenueId,
		DateTimeOffset startsAt,
		DateTimeOffset endsAt,
		int capacity,
		Gender genderPolicy,
		int minimumAge,
		int maximumAge,
		long regularPrice,
		long lastMinutePrice)
	{
		if (sessionId == Guid.Empty) throw BookableSessionErrors.InvalidSessionId();
		if (VenueId == Guid.Empty) throw BookableSessionErrors.InvalidVenueId();
		if (capacity <= 0) throw BookableSessionErrors.InvalidCapacity();

		var session = new BookableSession
		{
			Id = sessionId,
			VenueId = VenueId,
			Time = SessionTime.Set(startsAt, endsAt),
			Capacity = capacity,
			AdmissionRules = AdmissionPolicy.Set(genderPolicy, minimumAge, maximumAge),
			PricingRules = PricingPolicy.Set(regularPrice, lastMinutePrice),
			Status = SessionStatus.Scheduled
		};

		session.Raise(new SessionInitiatedEvent(sessionId, DateTimeOffset.UtcNow));

		return session;
	}

	public HoldResult Hold(Guid bookingId, string userId, DateTimeOffset now)
	{
		if (bookingId == Guid.Empty) throw BookableSessionErrors.InvalidBookingId();
		if (string.IsNullOrWhiteSpace(userId)) throw BookableSessionErrors.InvalidUserId();
		if (Status == SessionStatus.Cancelled) throw BookableSessionErrors.InvalidStatus();
		if (now >= Time.Start) throw BookableSessionErrors.InvalidHoldTime();
		if (AvailableSeats() <= 0) throw BookableSessionErrors.FullCapacity();
		if (_allocations.Any(seat => seat.BookingId == bookingId)) throw BookableSessionErrors.DuplicateHoldRequest();
		if (_allocations.Any(seat => seat.UserId == userId.Trim() && (seat.Status == SeatStatus.Held || seat.Status == SeatStatus.Confirmed)))
			throw BookableSessionErrors.DuplicateHoldRequest();

		var holdUntil = now.AddMinutes(20);

		var expiresAt = holdUntil < Time.Start
			? holdUntil
			: Time.Start;

		var isLastMinuteWindow = now >= Time.Start.AddMinutes(-20);

		var kind = isLastMinuteWindow
			? SessionKind.LastMinute
			: SessionKind.Regular;

		var seat = SeatAllocation.Allocate(
			bookingId,
			userId,
			kind,
			expiresAt);

		_allocations.Add(seat);

		return new HoldResult
		{
			SessionId = Id,
			VenueId = VenueId,
			UserId = seat.UserId,
			SeatId = seat.Id,
			Kind = seat.Kind,
			Price = seat.Kind == SessionKind.LastMinute ? PricingRules.LastMinutePrice : PricingRules.RegularPrice,
			ExpiresAt = seat.ExpiresAt,
			StartsAt = Time.Start,
			EndsAt = Time.End,
			Status = seat.Status
		};
	}

	public void ConfirmAllocation(Guid seatId, DateTimeOffset now)
	{
		if (seatId == Guid.Empty) throw BookableSessionErrors.InvalidSeatId();

		var targetSeat = _allocations.FirstOrDefault(seat => seat.Id == seatId);
		if (targetSeat is null) throw BookableSessionErrors.SeatNotFound();

		if (targetSeat.Status is SeatStatus.Cancelled)
			throw BookableSessionErrors.InvalidConfirmStatus();

		targetSeat.Confirm(now);
	}

	public void ReleaseAllocation(Guid seatId, DateTimeOffset now)
	{
		if (seatId == Guid.Empty)
			throw BookableSessionErrors.InvalidSeatId();

		var targetSeat = _allocations
			.FirstOrDefault(seat => seat.Id == seatId);

		if (targetSeat is null)
			throw BookableSessionErrors.SeatNotFound();

		var previousStatus = targetSeat.Status;
		var kind = targetSeat.Kind;

		if (previousStatus == SeatStatus.Confirmed && now >= Time.Start)
			throw BookableSessionErrors.InvalidCancelTime();

		targetSeat.Release();
	}

	public IReadOnlyList<Guid> ExpireStaleHolds(DateTimeOffset now)
	{
		var expiredHolds = _allocations
			.Where(seat =>
				seat.Status == SeatStatus.Held &&
				seat.ExpiresAt <= now)
			.ToList();

		foreach (var hold in expiredHolds)
		{
			hold.Release();
		}

		return expiredHolds.Select(hold => hold.BookingId).ToList();
	}

	public void ChangeCapacity(int newCapacity)
	{
		if (newCapacity < 0)
			throw BookableSessionErrors.InvalidCapacity();

		var occupiedSeats = _allocations.Count(seat =>
			seat.Status == SeatStatus.Held ||
			seat.Status == SeatStatus.Confirmed);

		if (newCapacity < occupiedSeats)
			throw BookableSessionErrors.CapacityLessThanOccupiedSeats();

		Capacity = newCapacity;

		var availableSeats = Capacity - occupiedSeats;
	}

	public void ApplyPricing(long regularPrice, long lastMinutePrice)
	{
		PricingRules = PricingPolicy.Set(regularPrice, lastMinutePrice);
	}



	private int AvailableSeats()
	{
		var occupied = _allocations.Count(seat => seat.Status == SeatStatus.Held || seat.Status == SeatStatus.Confirmed);
		return Capacity - occupied;
	}

}
