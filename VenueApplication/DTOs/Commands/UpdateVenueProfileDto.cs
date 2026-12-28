namespace VenueApplication.DTOs.Commands;

public record UpdateVenueProfileDto(
	Guid Id,
	string Name,
	double Latitude,
	double Longitude,
	string Province,
	string City,
	string Details,
	string PostalCode);
