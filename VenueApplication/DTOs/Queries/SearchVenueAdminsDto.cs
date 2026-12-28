namespace VenueApplication.DTOs.Queries;

public record SearchVenueAdminsDto(
	string UserId,
	string FirstName,
	string LastName,
	bool IsEnable
	);
