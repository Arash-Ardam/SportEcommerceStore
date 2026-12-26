namespace SchedulingDomain.Shared.ValueObjects
{
	public record SessionTime(DateOnly Date, TimeOnly StartsAt, TimeOnly EndsAt);
	
}
