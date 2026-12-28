using SharedKernel;
using VenueApplication.DTOs;
using VenueApplication.DTOs.Commands;
using VenueApplication.Mappers;
using VenueDomain.Venues;
using VenueDomain.Venues.Repositories;
using VenueDomain.Venues.ValueObjects;

namespace VenueApplication
{
	public sealed class VenueCommandsHandler(IVenueRepository venueRepo)
	{
		public Task<AggregateApplicationResult<VenueFullInfoDto>> RegisterAsync(
			RegisterVenueDto registerDto,
			CancellationToken cancellationToken)
		{
			return ApplicationExecutor.ExecuteAsync(
				async (ct) =>
				{
					var venue = Venue.Register(
						registerDto.Name,
						registerDto.FirstAdminUserId,
						registerDto.FirstAdminFirstName,
						registerDto.FirstAdminLastName,
						Address.Build(registerDto.Province, registerDto.City, registerDto.Details, registerDto.PostalCode),
						GeoLocation.Build(registerDto.Latitude, registerDto.Longitude), DateTimeOffset.UtcNow);

					await venueRepo.AddAsync(venue, ct);

					// TODO: UOW.Save

					return AggregateApplicationResult<VenueFullInfoDto>.ToSuccess(venue.ToFullInfo(), "باشگاه با موفقیت اضافه شد");
				},
				HandleVenueErrors<VenueFullInfoDto>,
				cancellationToken);
		}

		public Task<AggregateApplicationResult<VenueInfoDto>> UpdateProfileByAdminAsync(string userId ,UpdateVenueProfileDto updateDto, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(
				async (ct) =>
				{
					var venue = await venueRepo.GetAsync(updateDto.Id, cancellationToken);

					if (venue is null)
						return AggregateApplicationResult<VenueInfoDto>.ToNotFound(
							"VENUE_NOT_FOUND",
							"باشگاه موردنظر یافت نشد.");

					var newLocation = GeoLocation.Build(updateDto.Latitude, updateDto.Longitude);
					var newAddress = Address.Build(updateDto.Province, updateDto.City, updateDto.Details, updateDto.PostalCode);

					venue.UpdateProfile(userId, updateDto.Name);
					venue.Relocate(userId, newLocation, newAddress);

					// TODO: UOW.Save

					return AggregateApplicationResult<VenueInfoDto>.ToSuccess(venue.ToInfo(),"پروفایل باشگاه با موفقیت بروز شد");
				},
				HandleVenueErrors<VenueInfoDto>,
				cancellationToken);

		public Task<AggregateApplicationResult<VenueInfoDto>> UpdateProfileBySuperAdminAsync(UpdateVenueProfileDto updateDto, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(
				async (ct) =>
				{
					var venue = await venueRepo.GetAsync(updateDto.Id, cancellationToken);

					if (venue is null)
						return AggregateApplicationResult<VenueInfoDto>.ToNotFound(
							"VENUE_NOT_FOUND",
							"باشگاه موردنظر یافت نشد.");

					var newLocation = GeoLocation.Build(updateDto.Latitude, updateDto.Longitude);
					var newAddress = Address.Build(updateDto.Province, updateDto.City, updateDto.Details, updateDto.PostalCode);

					venue.UpdateProfile(updateDto.Name);
					venue.Relocate(newLocation, newAddress);


					// TODO: UOW.Save

					return AggregateApplicationResult<VenueInfoDto>.ToSuccess(venue.ToInfo(), "پروفایل باشگاه با موفقیت بروز شد");
				},
				HandleVenueErrors<VenueInfoDto>,
				cancellationToken);

		public Task<AggregateApplicationResult<VenueInfoDto>> RelocateByAdminAsync(string userId, RelocateDto relocateDto, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(relocateDto.Id, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult<VenueInfoDto>.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.Relocate(
					userId,
					GeoLocation.Build(relocateDto.Latitude, relocateDto.Longitude),
					Address.Build(relocateDto.Province, relocateDto.City, relocateDto.Details, relocateDto.PostalCode)
					);

				// TODO : UOW.Save

				return AggregateApplicationResult<VenueInfoDto>.ToSuccess(venue.ToInfo(), "موقعیت و آدرس باشگاه با موفقیت بروز شد");

			},
			HandleVenueErrors<VenueInfoDto>,
			cancellationToken);

		public Task<AggregateApplicationResult<VenueInfoDto>> RelocateBySuperAdminAsync(RelocateDto relocateDto, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(relocateDto.Id, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult<VenueInfoDto>.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.Relocate(
					GeoLocation.Build(relocateDto.Latitude, relocateDto.Longitude),
					Address.Build(relocateDto.Province, relocateDto.City, relocateDto.Details, relocateDto.PostalCode)
					);

				// TODO : UOW.Save

				return AggregateApplicationResult<VenueInfoDto>.ToSuccess(venue.ToInfo(), "موقعیت و آدرس باشگاه با موفقیت بروز شد");

			},
			HandleVenueErrors<VenueInfoDto>,
			cancellationToken);

		public Task<AggregateApplicationResult<VenueInfoDto>> AddFacilityAsync(string userId,Guid venueId, VenueFacilityDto facilityDto, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(venueId, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult<VenueInfoDto>.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.AddFacility(userId, Facility.Build(facilityDto.Title, facilityDto.Description));

				// TODO: UOW.Save

				return AggregateApplicationResult<VenueInfoDto>.ToSuccess(venue.ToInfo(), "امکانات مورد نظر به باشگاه با موفقیت اضافه شد");
			},
			HandleVenueErrors<VenueInfoDto>,
			cancellationToken);

		public Task<AggregateApplicationResult<VenueInfoDto>> RemoveFacilityAsync(string userId, Guid venueId,string facilityTitle, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(venueId, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult<VenueInfoDto>.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.RemoveFacility(userId, facilityTitle);

				// TODO: UOW.Save

				return AggregateApplicationResult<VenueInfoDto>.ToSuccess(venue.ToInfo(), "امکانات مورد نظر از باشگاه با موفقیت حذف شد");
			},
			HandleVenueErrors<VenueInfoDto>,
			cancellationToken);

		public Task<AggregateApplicationResult<VenueFullInfoDto>> AddAdminAsync(AddAdminDto addAdminDto, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(addAdminDto.VenueId, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult<VenueFullInfoDto>.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.AddAdmin(addAdminDto.UserId, addAdminDto.Firstname, addAdminDto.LastName, DateTimeOffset.Now);

				// TODO: UOW.Save

				return AggregateApplicationResult<VenueFullInfoDto>.ToSuccess(venue.ToFullInfo(), "ادمین باشگاه با موفقیت اضافه شد");
			},
			HandleVenueErrors<VenueFullInfoDto>,
			cancellationToken);

		public Task<AggregateApplicationResult<VenueFullInfoDto>> RemoveAdminAsync(Guid venueId,string userId, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(venueId, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult<VenueFullInfoDto>.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.RemoveAdmin(userId);

				// TODO: UOW.Save

				return AggregateApplicationResult<VenueFullInfoDto>.ToSuccess(venue.ToFullInfo(), "ادمین باشگاه با موفقیت حذف شد");
			},
			HandleVenueErrors<VenueFullInfoDto>,
			cancellationToken);

		public Task<AggregateApplicationResult> ChangeAdminStatusAsync(AdminStatusDto statusDto, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(statusDto.VenueId, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.ChangeAdminStatus(statusDto.UserId, statusDto.Status);

				// TODO: UOW.Save

				return AggregateApplicationResult.ToSuccess("وضعیت ادمین باشگاه با موفقیت تغییر کرد");
			},
			HandleVenueErrors,
			cancellationToken);

		public Task<AggregateApplicationResult> ChangeAdminsStatusAsync(AdminsStatusDto adminsStatusDto, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(adminsStatusDto.VenueId, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.ChangeAdminsStatus(adminsStatusDto.Status);

				// TODO: UOW.Save

				return AggregateApplicationResult.ToSuccess("وضعیت تمامی ادمین های باشگاه با موفقیت تغییر کرد");
			},
			HandleVenueErrors,
			cancellationToken);

		public Task<AggregateApplicationResult> SuspendAsync(Guid venueId, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(venueId, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.Suspend();

				// TODO: UOW.Save

				return AggregateApplicationResult.ToSuccess("باشگاه با موفقیت معلق شد");
			},
			HandleVenueErrors,
			cancellationToken);

		public Task<AggregateApplicationResult> ActivateAsync(Guid venueId, CancellationToken cancellationToken)
			=> ApplicationExecutor.ExecuteAsync(async (ct) =>
			{
				var venue = await venueRepo.GetAsync(venueId, cancellationToken);

				if (venue is null)
					return AggregateApplicationResult.ToNotFound(
						"VENUE_NOT_FOUND",
						"باشگاه موردنظر یافت نشد.");

				venue.Activate();

				// TODO: UOW.Save

				return AggregateApplicationResult.ToSuccess("باشگاه با موفقیت فعال شد");
			},
			HandleVenueErrors,
			cancellationToken);


		private AggregateApplicationResult HandleVenueErrors(DomainException ex)
		{
			return ex.Code switch
			{
				VenueErrorCodes.NullVenueName or VenueErrorCodes.InvalidVenueName or
				VenueErrorCodes.InvalidVenueStatusTransition or VenueErrorCodes.DuplicateFacility or
				VenueErrorCodes.InvalidFacilityTitle or VenueErrorCodes.AdminNullUserId or
				VenueErrorCodes.DuplicateAdmin or VenueErrorCodes.InvalidAddress or
				VenueErrorCodes.InvalidPostalCode or VenueErrorCodes.InvalidLocation or
				VenueErrorCodes.InvalidLatitude or VenueErrorCodes.InvalidLongitude or
				VenueErrorCodes.AdminNullFirstName or VenueErrorCodes.AdminNullLastName
					=> AggregateApplicationResult.ToValidationError(ex.Code, ex.Description),

				VenueErrorCodes.FacilityNotFound or VenueErrorCodes.AdminNotFound
					=> AggregateApplicationResult.ToNotFound(ex.Code, ex.Description),

				VenueErrorCodes.AdminRemoveLimit
					=> AggregateApplicationResult.ToInvariantError(ex.Code, ex.Description),

				_ => AggregateApplicationResult.ToException(ex.Message)
			};
		}

		private AggregateApplicationResult<T> HandleVenueErrors<T>(DomainException ex)
		{
			return ex.Code switch
			{
				VenueErrorCodes.NullVenueName or VenueErrorCodes.InvalidVenueName or
				VenueErrorCodes.InvalidVenueStatusTransition or VenueErrorCodes.DuplicateFacility or
				VenueErrorCodes.InvalidFacilityTitle or VenueErrorCodes.AdminNullUserId or
				VenueErrorCodes.DuplicateAdmin or VenueErrorCodes.InvalidAddress or
				VenueErrorCodes.InvalidPostalCode or VenueErrorCodes.InvalidLocation or
				VenueErrorCodes.InvalidLatitude or VenueErrorCodes.InvalidLongitude or
				VenueErrorCodes.AdminNullFirstName or VenueErrorCodes.AdminNullLastName
					=> AggregateApplicationResult<T>.ToValidationError(ex.Code, ex.Description),

				VenueErrorCodes.FacilityNotFound or VenueErrorCodes.AdminNotFound
					=> AggregateApplicationResult<T>.ToNotFound(ex.Code, ex.Description),

				VenueErrorCodes.AdminRemoveLimit 
					=> AggregateApplicationResult<T>.ToInvariantError(ex.Code, ex.Description),

				_ => AggregateApplicationResult<T>.ToException(ex.Message)
			};
		}

	}
}
