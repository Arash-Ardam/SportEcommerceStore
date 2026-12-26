using BookingDomain.BookableSessions.ValueObjects;
using SharedKernel;

namespace BookingDomain.BookableSessions.Entities;

public class SeatAllocation : Entity<Guid>
{
	public Guid BookingId { get; private set; }
	public string UserId { get; private set; }
	public SessionKind Kind { get; private set; }
	public SeatStatus Status { get; private set; }
	public DateTimeOffset ExpiresAt { get; private set; }


	private SeatAllocation() { }

	public static SeatAllocation Allocate(Guid bookingId, string userId, SessionKind kind, DateTimeOffset expiresAt)
	{
		if (bookingId == Guid.Empty) throw BookableSessionErrors.InvalidBookingId();
		if (string.IsNullOrWhiteSpace(userId)) throw BookableSessionErrors.InvalidUserId();


		return new SeatAllocation
		{
			Id = Guid.NewGuid(),
			BookingId = bookingId,
			UserId = userId.Trim(),
			Kind = kind,
			Status = SeatStatus.Held,
			ExpiresAt = expiresAt
		};
	}

	internal void Confirm(DateTimeOffset now)
	{
		if (Status != SeatStatus.Held)
			throw BookableSessionErrors.InvalidConfirmStatus();

		if (now >= ExpiresAt)
			throw BookableSessionErrors.InvalidConfirmTime();

		Status = SeatStatus.Confirmed;
	}

	internal void Release()
	{
		if (Status is not (SeatStatus.Held or SeatStatus.Confirmed))
			throw BookableSessionErrors.InvalidReleaseStatus();

		Status = SeatStatus.Cancelled;
	}
}
