namespace VenueDomain.Venues.Repositories
{
	public interface IVenueRepository
	{
		Task<Venue> AddAsync(Venue entity,CancellationToken ct);
		Task<Venue?> GetAsync(Guid id, CancellationToken cancellationToken);

	}
}
