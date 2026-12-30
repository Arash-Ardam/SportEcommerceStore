using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VenueDomain.Venues.Entities;

namespace VenueInfrastructure.Persistence.Configurations;

public sealed class VenueAdminConfiguration: IEntityTypeConfiguration<VenueAdmin>
{
	public void Configure(EntityTypeBuilder<VenueAdmin> builder)
	{
		builder.ToTable("VenueAdmins");

		builder.HasKey(admin => admin.Id);

		builder.Property(admin => admin.UserId)
			.HasMaxLength(100)
			.IsRequired();

		builder.Property(admin => admin.FirstName)
			.HasMaxLength(100)
			.IsRequired();

		builder.Property(admin => admin.LastName)
			.HasMaxLength(100)
			.IsRequired();

		// VenueId همان shadow property مربوط به رابطه است.
		builder.HasIndex("VenueId", nameof(VenueAdmin.UserId))
			.IsUnique();
	}
}