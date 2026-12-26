using SharedKernel;

namespace BookingDomain.Events
{
	public sealed record SessionInitiatedEvent(Guid sessionId,DateTimeOffset initiatedDate) : AggregateEvent;
	
}
