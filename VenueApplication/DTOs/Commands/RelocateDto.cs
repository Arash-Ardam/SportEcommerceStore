namespace VenueApplication.DTOs.Commands;

public record RelocateDto(
	Guid Id,
	double Latitude,
	double Longitude,
	string Province,
	string City,
	string Details,
	string PostalCode);
