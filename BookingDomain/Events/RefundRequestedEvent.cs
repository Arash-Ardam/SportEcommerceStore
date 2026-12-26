using SharedKernel;

namespace BookingDomain.Events
{
	public sealed record RefundRequestedEvent(Guid BookingId, Guid PaymentId, string UserId, Guid VenueId) : AggregateEvent;

}
