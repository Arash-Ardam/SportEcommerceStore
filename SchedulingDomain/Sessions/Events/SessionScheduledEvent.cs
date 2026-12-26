using SchedulingDomain.Shared.ValueObjects;
using SharedKernel;

namespace SchedulingDomain.Sessions.Events
{
	public record SessionScheduledEvent( 
	Guid SessionId,
	Guid VenueId,
	DateTimeOffset StartsAt,
	DateTimeOffset EndsAt,
	int Capacity,
	Gender GenderPolicy,
	int MinimumAge,
	int MaximumAge,
	long RegularPrice,
	long LastMinutePrice) : AggregateEvent;


	public record SessionPricingChangedEvent(Guid SessionId, long BasePrice, long LastMinutePrice) : AggregateEvent;
	public record SessionCancelledEvent(Guid SessionId,DateTimeOffset cancellationDate,string reason) : AggregateEvent;

}
