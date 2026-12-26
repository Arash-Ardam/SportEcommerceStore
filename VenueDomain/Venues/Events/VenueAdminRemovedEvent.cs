using SharedKernel;

namespace VenueDomain.Venues.Events
{
    public record VenueAdminRemovedEvent(Guid VenueId, string UserId) : AggregateEvent;
}
