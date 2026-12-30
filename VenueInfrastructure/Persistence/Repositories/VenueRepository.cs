using Microsoft.EntityFrameworkCore;
using VenueDomain.Venues;
using VenueDomain.Venues.Repositories;

namespace VenueInfrastructure.Persistence.Repositories;

internal sealed class VenueRepository(VenueDbContext dbContext) : IVenueRepository
{
	public async Task<Venue> AddAsync(Venue entity, CancellationToken ct)
	{
		var resultModel = await dbContext.Venues.AddAsync(entity, ct);

		return resultModel.Entity;
	}

	public Task<Venue?> GetAsync(Guid id, CancellationToken cancellationToken)
	{
		return dbContext
			.Venues
			.Include(venue => venue.Facilities)
			.Include(venue => venue.Admins)
			.FirstOrDefaultAsync(venue => venue.Id == id, cancellationToken);
	}

}
