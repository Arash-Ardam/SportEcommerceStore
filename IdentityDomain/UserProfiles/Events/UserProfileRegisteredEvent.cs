using SharedKernel;

namespace IdentityDomain.UserProfiles.Events
{
	public record UserProfileRegisteredEvent(string UserId) : AggregateEvent;
	
	
}
