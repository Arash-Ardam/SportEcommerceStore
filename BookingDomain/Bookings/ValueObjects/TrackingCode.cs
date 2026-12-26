namespace BookingDomain.Bookings.ValueObjects
{
	public sealed class TrackingCode
	{
		public string? Value { get; private set; }

		private TrackingCode()
		{

		}

		public static TrackingCode Set()
		{
			return new TrackingCode
			{
				Value = Random.Shared.Next(10000000, 99999999).ToString()
			};
		}
	}
}
