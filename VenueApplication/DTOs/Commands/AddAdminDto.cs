namespace VenueApplication.DTOs.Commands;

public record AddAdminDto(
	Guid VenueId,
	string UserId,
	string Firstname,
	string LastName
);
