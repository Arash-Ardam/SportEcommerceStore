using SharedKernel;
using VenueDomain.Venues.ValueObjects;

namespace VenueDomain.Venues.Events
{
    public record VenueCreatedEvent(
        Guid VenueId,
        string Name,
        Address Address,
        GeoLocation Location) : AggregateEvent;
}
