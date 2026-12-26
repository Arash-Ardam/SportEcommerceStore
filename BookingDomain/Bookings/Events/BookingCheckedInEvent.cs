using SharedKernel;

namespace BookingDomain.Bookings.Events
{
	public sealed record BookingCheckedInEvent(Guid BookingId, Guid SessionId, Guid VenueId, DateTimeOffset CheckInTime) : AggregateEvent;

}
