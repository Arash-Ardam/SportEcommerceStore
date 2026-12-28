namespace VenueApplication.DTOs.Commands;

public record RegisterVenueDto(
	string Name,
	string FirstAdminUserId,
	string FirstAdminFirstName,
	string FirstAdminLastName,
	string Province,
	string City,
	string Details,
	string PostalCode,
	double Latitude,
	double Longitude);