using VenueDomain.Venues.ValueObjects;

namespace VenueApplication.DTOs.Queries;

public record VenueFindDto(
	string Name,
	string PostalCode,
	double Latitude,
	double Longitude
	);
