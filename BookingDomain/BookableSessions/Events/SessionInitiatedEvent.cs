using SharedKernel;

namespace BookingDomain.BookableSessions.Events
{
	public sealed record SessionInitiatedEvent(Guid sessionId,DateTimeOffset initiatedDate) : AggregateEvent;
	
}
