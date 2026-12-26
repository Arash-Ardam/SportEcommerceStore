namespace BookingDomain.BookableSessions.ValueObjects;

public record HoldResult
{
	internal HoldResult()
	{
		
	}
	public Guid SessionId { get; internal set; }
	public Guid VenueId { get; internal set; }
	public Guid SeatId { get; internal set; }
	public string UserId { get; internal set; }
	public SessionKind Kind { get; internal set; }
	public DateTimeOffset ExpiresAt { get; internal set; }
	public DateTimeOffset StartsAt { get; internal set; }
	public DateTimeOffset EndsAt { get; internal set; }
	public long Price { get; internal set; }
	public SeatStatus Status { get; internal set; }
}
