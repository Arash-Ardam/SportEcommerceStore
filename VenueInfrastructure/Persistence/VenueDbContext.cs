using Microsoft.EntityFrameworkCore;
using VenueDomain.Venues;

namespace VenueInfrastructure.Persistence
{
	internal sealed class VenueDbContext(DbContextOptions<VenueDbContext> options) : DbContext(options)
	{
		public DbSet<Venue> Venues => Set<Venue>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.HasDefaultSchema("venue");

			modelBuilder.ApplyConfigurationsFromAssembly(typeof(VenueDbContext).Assembly);
		}
	}
}
