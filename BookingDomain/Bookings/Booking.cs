using BookingDomain.BookableSessions.ValueObjects;
using BookingDomain.Bookings.Events;
using BookingDomain.Bookings.ValueObjects;
using SharedKernel;

namespace BookingDomain.Bookings
{
	public sealed class Booking : AggregateRoot<Guid>
	{
		public string UserId { get; private set; }
		public Guid SessionId { get; private set; }
		public Guid VenueId { get; private set; }
		public Guid SeatId { get; private set; }
		public long Price { get; private set; }
		public SessionKind Kind { get; private set; }
		public DateTimeOffset HoldExpiresAt { get; private set; }
		public DateTimeOffset SessionStartsAt { get; private set; }
		public DateTimeOffset SessionEndsAt { get; private set; }
		public DateTimeOffset? CancelledAt { get; private set; }
		public DateTimeOffset? CheckedInAt { get; private set; }
		public DateTimeOffset? NoShowMarkedAt { get; private set; }
		public TrackingCode? TrackingCode { get; private set; }
		public Guid PaymentId { get; private set; }
		public BookingStatus Status { get; private set; }
		internal Booking() { }

		public static Booking Place(
			Guid bookingId,
			Guid sessionId,
			Guid venueId,
			Guid seatId,
			string userId,
			long price,
			SessionKind kind,
			DateTimeOffset holdExpiresAt,
			DateTimeOffset startsAt,
			DateTimeOffset endsAt)
		{
			if (bookingId == Guid.Empty) throw BookingErrors.InvalidBookingId();
			if (sessionId == Guid.Empty) throw BookingErrors.InvalidSessionId();
			if (venueId == Guid.Empty) throw BookingErrors.InvalidVenueId();
			if (seatId == Guid.Empty) throw BookingErrors.InvalidSeatId();
			if (string.IsNullOrWhiteSpace(userId)) throw BookingErrors.InvalidUserId();
			if (price <= 0) throw BookingErrors.InvalidPrice();
			if (holdExpiresAt == default) throw BookingErrors.InvalidHoldExpiresAt();
			if (startsAt == default) throw BookingErrors.InvalidStartsAt();
			if (endsAt == default) throw BookingErrors.InvalidEndsAt();
			if (holdExpiresAt > startsAt) throw BookingErrors.InvalidStartsAt();
			if (startsAt >= endsAt) throw BookingErrors.InvalidStartsAt();

			return new Booking
			{
				Id = bookingId,
				SeatId = seatId,
				SessionId = sessionId,
				VenueId = venueId,
				UserId = userId.Trim(),
				Price = price,
				Kind = kind,
				HoldExpiresAt = holdExpiresAt,
				SessionStartsAt = startsAt,
				SessionEndsAt = endsAt,
				Status = BookingStatus.Held
			};
		}

		public void Confirm(Guid paymentId, DateTimeOffset now)
		{
			if (paymentId == Guid.Empty) throw BookingErrors.InvalidPaymentId();
			if (Status is not BookingStatus.Held)
				throw BookingErrors.InvalidConfirmStatus();

			if (HoldExpiresAt <= now)
			{
				Status = BookingStatus.Expired;
				Raise(new RefundRequestedEvent(Id, paymentId, UserId, VenueId));
				return;
			}

			PaymentId = paymentId;
			TrackingCode = TrackingCode.Set();
			Status = BookingStatus.Confirmed;
		}

		public void Expire(DateTimeOffset now)
		{
			if (Status != BookingStatus.Held)
				throw BookingErrors.InvalidExpireStatus();

			if (now < HoldExpiresAt)
				throw BookingErrors.HoldNotExpired();

			Status = BookingStatus.Expired;
		}

		public void CancelByUser(DateTimeOffset now)
		{
			if (Status is not (BookingStatus.Confirmed or BookingStatus.Held))
				throw BookingErrors.InvalidCancellationStatus();

			var cancellationDeadline = SessionStartsAt.AddMinutes(-15);

			if (now > cancellationDeadline)
				throw BookingErrors.CancellationDeadlinePassed();

			if (Status is BookingStatus.Confirmed)
				Raise(new RefundRequestedEvent(Id, PaymentId, UserId, VenueId));

			Status = BookingStatus.CancelledByUser;
			CancelledAt = now;
		}

		public void CancelByVenue(DateTimeOffset cancelledAt)
		{
			if (Status is not (BookingStatus.Held or BookingStatus.Confirmed))
				throw BookingErrors.InvalidCancellationStatus();

			if (Status is BookingStatus.Confirmed)
				Raise(new RefundRequestedEvent(Id, PaymentId, UserId, VenueId));

			Status = BookingStatus.CancelledByVenue;
			CancelledAt = cancelledAt;
		}

		public void CheckIn(string trackingCode, Guid adminVenueId, DateTimeOffset now)
		{
			if (Status != BookingStatus.Confirmed)
				throw BookingErrors.InvalidCheckInStatus();

			if (string.IsNullOrWhiteSpace(trackingCode) || TrackingCode is null || trackingCode.Trim() != TrackingCode.Value)
			{
				throw BookingErrors.InvalidTrackingCode();
			}

			if (adminVenueId != VenueId)
				throw BookingErrors.InvalidVenue();

			if (now < SessionStartsAt || now >= SessionEndsAt)
				throw BookingErrors.InvalidCheckInTime();

			Status = BookingStatus.CheckedIn;
			CheckedInAt = now;

			Raise(new BookingCheckedInEvent(
				Id,
				SessionId,
				VenueId,
				now));
		}

		public void MarkNoShow(DateTimeOffset now)
		{
			if (Status != BookingStatus.Confirmed)
				throw BookingErrors.InvalidNoShowStatus();

			if (now < SessionEndsAt)
				throw BookingErrors.SessionNotEnded();

			Status = BookingStatus.NoShow;
			NoShowMarkedAt = now;
		}

	}
}
