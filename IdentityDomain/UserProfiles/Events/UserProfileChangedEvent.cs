using SharedKernel;

namespace IdentityDomain.UserProfiles.Events
{
	public record UserProfileChangedEvent(string UserId) : AggregateEvent;
	
}
