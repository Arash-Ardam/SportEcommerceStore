using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VenueDomain.Venues;

namespace VenueInfrastructure.Persistence.Configurations;

public sealed class VenueConfiguration: IEntityTypeConfiguration<Venue>
{
	public void Configure(EntityTypeBuilder<Venue> builder)
	{
		builder.ToTable("Venues");

		builder.HasKey(venue => venue.Id);

		builder.Property(venue => venue.Name)
			.HasMaxLength(Venue.NameMaxLength)
			.IsRequired();

		builder.Property(venue => venue.Status)
			.IsRequired();

		// Eventها وضعیت موقت در حافظه هستند، نه ستون Venue.
		builder.Ignore(venue => venue.Events);

		builder.OwnsOne(venue => venue.Address, address =>
		{
			address.Property(value => value.Province)
				.IsRequired();

			address.Property(value => value.City)
				.IsRequired();

			address.Property(value => value.Details)
				.IsRequired();

			address.Property(value => value.PostalCode)
				.HasMaxLength(10)
				.IsRequired();
		});

		builder.OwnsOne(venue => venue.Location, location =>
		{
			location.Property(value => value.Latitude)
				.IsRequired();

			location.Property(value => value.Longitude)
				.IsRequired();
		});

		builder
			.HasMany(venue => venue.Admins)
			.WithOne()
			.HasForeignKey("VenueId")
			.OnDelete(DeleteBehavior.Cascade);

		/*
		 * This henlps to efCore to write data while applications denied to write on ReadOnly fields 
		 */
		builder
			.Navigation(venue => venue.Admins)
			.HasField("_admins")
			.UsePropertyAccessMode(PropertyAccessMode.Field);


		builder.OwnsMany(venue => venue.Facilities, facility =>
		{
			facility.ToTable("VenueFacilities");

			facility.WithOwner()
				.HasForeignKey("VenueId");

			facility.Property<Guid>("Id")
				.ValueGeneratedOnAdd();

			facility.HasKey("Id");

			facility.Property(value => value.Title)
				.HasMaxLength(100)
				.IsRequired();

			facility.Property(value => value.Description)
				.IsRequired(false);
		});

		/*
		* This henlps to efCore to write data while applications denied to write on ReadOnly fields 
		*/
		builder.Navigation(venue => venue.Facilities)
			.HasField("_facilities")
			.UsePropertyAccessMode(PropertyAccessMode.Field);
	}
}