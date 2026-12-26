using SharedKernel;

namespace VenueDomain.Venues.Events
{
    public record VenueAdminAddedEvent(Guid VenueId, string UserId) : AggregateEvent;
}
