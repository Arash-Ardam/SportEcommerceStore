using SharedKernel;
using VenueApplication.DTOs;
using VenueDomain.Venues;

namespace VenueApplication.Mappers
{
	public static class VenueResultMapper
	{
		public static VenueFullInfoDto ToFullInfo(this Venue venue)
			=> new VenueFullInfoDto
			{
				Id = venue.Id,
				Name = venue.Name,
				Status = venue.Status.ToDisplay(),
				Address = new VenueAddressDto
				{
					Province = venue.Address.Province,
					City = venue.Address.City,
					PostalCode = venue.Address.PostalCode,
					Details = venue.Address.Details
				},
				Location = new VenueLocationDto
				{
					Latitude = venue.Location.Latitude,
					Longitude = venue.Location.Longitude
				},
				Facilities = venue.Facilities.Select(fac => new VenueFacilityDto
				{
					Title = fac.Title,
					Description = fac.Description
				}).ToList(),

				Admins = venue.Admins.Select(admin => new VenueAdminDto
				{
					UserId = admin.UserId,
					FirstName = admin.FirstName,
					LastName = admin.LastName,
					IsEnable = admin.IsEnable
				}).ToList()
			};

		public static VenueInfoDto ToInfo(this Venue venue)
			=> new VenueInfoDto
			{
				Id = venue.Id,
				Name = venue.Name,
				Status = venue.Status.ToDisplay(),
				Address = new VenueAddressDto
				{
					Province = venue.Address.Province,
					City = venue.Address.City,
					PostalCode = venue.Address.PostalCode,
					Details = venue.Address.Details
				},
				Location = new VenueLocationDto
				{
					Latitude = venue.Location.Latitude,
					Longitude = venue.Location.Longitude
				}
			};
	}
}
