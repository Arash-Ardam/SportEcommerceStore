namespace VenueApplication.DTOs;


public class VenueFullInfoDto
{
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string Status { get; set; } = string.Empty;
	public VenueAddressDto Address { get; set; } = new();
	public VenueLocationDto Location { get; set; } = new();
	public List<VenueFacilityDto> Facilities { get; set; } = new();
	public List<VenueAdminDto> Admins { get; set; } = new();
}

public class VenueInfoDto
{
	public Guid Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string Status { get; set; } = string.Empty;
	public VenueAddressDto Address { get; set; } = new();
	public VenueLocationDto Location { get; set; } = new();
}


public class VenueAddressDto
{
	public string Province { get; set; } = string.Empty;
	public string City { get; set; } = string.Empty;
	public string Details { get; set; } = string.Empty;
	public string PostalCode { get; set; } = string.Empty;
}

public record VenueLocationDto
{
	public double Latitude { get; set; }
	public double Longitude { get; set; }
}

public record VenueFacilityDto
{
	public string Title { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
}

public record VenueAdminDto
{
	public string UserId { get; set; } = string.Empty;
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public bool IsEnable { get; set; } 
}
