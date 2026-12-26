using SharedKernel;

namespace VenueDomain.Venues.Events
{
    public record VenueProfileUpdatedEvent(
        Guid VenueId,
        string Name) : AggregateEvent;
}
