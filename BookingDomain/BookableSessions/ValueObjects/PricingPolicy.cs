namespace BookingDomain.BookableSessions.ValueObjects;

public record PricingPolicy
{
	public long RegularPrice { get; private set; }
	public long LastMinutePrice { get; private set; }

	private PricingPolicy() { }

	public static PricingPolicy Set(long regularPrice, long lastMinutePrice)
	{
		if (regularPrice <= 0 || lastMinutePrice <= 0)
			throw BookableSessionErrors.InvalidPricingPolicy();
		return new PricingPolicy
		{
			RegularPrice = regularPrice,
			LastMinutePrice = lastMinutePrice
		};
	}
}
