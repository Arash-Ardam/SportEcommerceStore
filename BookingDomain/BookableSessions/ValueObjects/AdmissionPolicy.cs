namespace BookingDomain.BookableSessions.ValueObjects;

public record AdmissionPolicy
{
	public Gender Gender { get; private set; }
	public int MinAge { get; private set; }
	public int MaxAge { get; private set; }

	private AdmissionPolicy() { }

	public static AdmissionPolicy Set(Gender gender, int minAge, int maxAge)
	{
		if (minAge < 0 || maxAge < 0 || minAge > maxAge)
			throw BookableSessionErrors.InvalidAdmissionPolicyAge();
		return new AdmissionPolicy
		{
			Gender = gender,
			MinAge = minAge,
			MaxAge = maxAge
		};
	}

}
