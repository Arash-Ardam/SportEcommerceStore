using SharedKernel;
using VenueDomain.Venues.ValueObjects;

namespace VenueDomain.Venues.Events
{
    public record VenueStatusChangedEvent(Guid VenueId, VenueStatus NewStatus) : AggregateEvent;
}
