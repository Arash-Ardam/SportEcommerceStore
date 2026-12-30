using VenueDomain.Venues.ValueObjects;

namespace VenueApplication.DTOs.Queries;

public record VenueSearchDto(
	string? Name,
	VenueStatus? Status,
	string? Province,
	List<string>? Cities,
	string? PostalCode,
	double? Latitude,
	double? Longitude,
	List<VenueFacilityDto>? VenueFacilities,
	int PageSize = 1,
	int PageNumber = 20);

