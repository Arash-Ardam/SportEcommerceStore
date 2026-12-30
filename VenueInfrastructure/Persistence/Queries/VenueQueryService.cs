using LinqKit;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using VenueApplication.DTOs;
using VenueApplication.DTOs.Queries;
using VenueApplication.Services;
using VenueDomain.Venues;
using VenueDomain.Venues.Entities;

namespace VenueInfrastructure.Persistence.Queries;

internal class VenueQueryService(VenueDbContext dbContext) : IVenueQueryService
{
	public Task<bool> AnyAsync(Guid venueId, CancellationToken cancellationToken)
	{
		return dbContext.Venues.AnyAsync(venue => venue.Id == venueId, cancellationToken);
	}

	public Task<VenueFullInfoDto?> GetFullInfoAsync(Guid venueId, CancellationToken cancellationToken)
	{
		return dbContext
			.Venues
			.Select(model => new VenueFullInfoDto
			{
				Id = model.Id,

				Name = model.Name,

				Status = model.Status.ToDisplay(),

				Address = new VenueAddressDto
					{
						Province = model.Address.Province,
						City = model.Address.City,
						Details = model.Address.Details,
						PostalCode = model.Address.PostalCode
					},

				Location = new VenueLocationDto
					{
						Latitude = model.Location.Latitude,
						Longitude = model.Location.Longitude
					},

				Facilities = model.Facilities.Select(facility =>
					new VenueFacilityDto
					{
						Title = facility.Title,
						Description = facility.Description
					}).ToList(),

				Admins = model.Admins.Select(admin =>
					new VenueAdminDto
					{
						UserId = admin.UserId,
						FirstName = admin.FirstName,
						LastName = admin.LastName,
						IsEnable = admin.IsEnable
					}).ToList()
			})
			.FirstOrDefaultAsync(venue => venue.Id == venueId, cancellationToken);
	}

	public Task<VenueInfoDto?> GetInfoAsync(Guid venueId, CancellationToken cancellationToken)
	{
		return dbContext
			.Venues
			.Select(model => new VenueInfoDto
			{
				Id = model.Id,

				Name = model.Name,

				Status = model.Status.ToDisplay(),

				Address = new VenueAddressDto
				{
					Province = model.Address.Province,
					City = model.Address.City,
					Details = model.Address.Details,
					PostalCode = model.Address.PostalCode
				},

				Location = new VenueLocationDto
				{
					Latitude = model.Location.Latitude,
					Longitude = model.Location.Longitude
				}
			})
			.FirstOrDefaultAsync(venue => venue.Id == venueId, cancellationToken);
	}

	public async Task<PagedData<VenueAdminDto>> SearchAdminsAsync(
		Guid venueId,
		SearchVenueAdminsDto searchDto,
		CancellationToken cancellationToken)
	{
		var pageNumber = searchDto.PageNumber;
		var pageSize = searchDto.PageSize;

		var query = dbContext.Venues
			.AsNoTracking()
			.Where(venue => venue.Id == venueId)
			.SelectMany(venue => venue.Admins);

		if (!string.IsNullOrWhiteSpace(searchDto.UserId))
		{
			var userId = searchDto.UserId.Trim();
			query = query.Where(admin => admin.UserId == userId);
		}

		if (!string.IsNullOrWhiteSpace(searchDto.FirstName))
		{
			var firstName = searchDto.FirstName.Trim();
			query = query.Where(admin => admin.FirstName.Contains(firstName));
		}

		if (!string.IsNullOrWhiteSpace(searchDto.LastName))
		{
			var lastName = searchDto.LastName.Trim();
			query = query.Where(admin => admin.LastName.Contains(lastName));
		}

		if (searchDto.IsEnable.HasValue)
		{
			var isEnabled = searchDto.IsEnable.Value;
			query = query.Where(admin => admin.IsEnable == isEnabled);
		}

		var totalRecords = await query.LongCountAsync(cancellationToken);

		var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

		var skip = checked((pageNumber - 1) * pageSize);

		var items = await query
			.OrderBy(admin => admin.FirstName)
			.ThenBy(admin => admin.LastName)
			.ThenBy(admin => admin.Id)
			.Skip(skip)
			.Take(pageSize)
			.Select(admin => new VenueAdminDto
			{
				UserId = admin.UserId,
				FirstName = admin.FirstName,
				LastName = admin.LastName,
				IsEnable = admin.IsEnable
			})
			.ToListAsync(cancellationToken);

		return new PagedData<VenueAdminDto>(
			Items: items,
			TotalRecords: totalRecords,
			PageNumber: pageNumber,
			PageSize: pageSize,
			TotalPages: totalPages,
			HasNextPage: pageNumber < totalPages);
	}

	public async Task<PagedData<VenueInfoDto>> SearchAsync(VenueSearchDto searchDto, CancellationToken cancellationToken)
	{
		var pageNumber = searchDto.PageNumber;
		var pageSize = searchDto.PageSize;

		var query = dbContext.Venues.AsNoTracking();

		if (!string.IsNullOrWhiteSpace(searchDto.Name))
			query = query.Where(venue => venue.Name.Contains(searchDto.Name));

		if (!string.IsNullOrWhiteSpace(searchDto.Province))
			query = query.Where(venue => venue.Address.Province.Contains(searchDto.Province));

		if (searchDto.Cities is { Count : > 0 } cities)
			query = query.Where(venue => cities.Contains(venue.Address.City));

		if (!string.IsNullOrWhiteSpace(searchDto.PostalCode))
			query = query.Where(venue => venue.Address.PostalCode == searchDto.PostalCode);

		if (searchDto.Latitude.HasValue)
			query = query.Where(venue => venue.Location.Latitude == searchDto.Latitude.Value);

		if (searchDto.Longitude.HasValue)
			query = query.Where(venue => venue.Location.Longitude == searchDto.Longitude.Value);

		if (searchDto.Status.HasValue)
		{
			var status = searchDto.Status.Value;
			query = query.Where(venue => venue.Status == status);
		}

		if (searchDto.VenueFacilities is { Count: > 0 } facilities)
		{
			foreach (var facility in facilities)
			{
				if (string.IsNullOrWhiteSpace(facility.Title))
					continue;

				var title = facility.Title.Trim();

				query = query.Where(venue =>
					venue.Facilities.Any(item => item.Title == title));
			}
		}

		var totalRecords = await query.LongCountAsync(cancellationToken);

		var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

		var skip = checked((pageNumber - 1) * pageSize);

		var items = await query
			.OrderBy(admin => admin.Name)
			.ThenBy(admin => admin.Id)
			.Skip(skip)
			.Take(pageSize)
			.Select(model => new VenueInfoDto
			{
				Id = model.Id,
				Name = model.Name,
				Status = model.Status.ToDisplay(),
				Address = new VenueAddressDto
				{
					Province = model.Address.Province,
					City = model.Address.City,
					Details = model.Address.Details,
					PostalCode = model.Address.PostalCode
				},
				Location = new VenueLocationDto
				{
					Latitude = model.Location.Latitude,
					Longitude = model.Location.Longitude
				}
			})
			.ToListAsync(cancellationToken);

		return new PagedData<VenueInfoDto>(
			Items: items,
			TotalRecords: totalRecords,
			PageNumber: pageNumber,
			PageSize: pageSize,
			TotalPages: totalPages,
			HasNextPage: pageNumber < totalPages);
	}
}
