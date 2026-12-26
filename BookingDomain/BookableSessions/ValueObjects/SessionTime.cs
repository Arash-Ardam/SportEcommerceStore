namespace BookingDomain.BookableSessions.ValueObjects;

public record SessionTime
{
	public DateTimeOffset Start { get; private set; }
	public DateTimeOffset End { get; private set; }

	private SessionTime() { }

	public static SessionTime Set(DateTimeOffset start, DateTimeOffset end)
	{
		if (start == default || end == default)
			throw BookableSessionErrors.InvalidSessionTime();

		if (start >= end)
			throw BookableSessionErrors.InvalidSessionTime();

		return new SessionTime
		{
			Start = start,
			End = end
		};
	}
}
