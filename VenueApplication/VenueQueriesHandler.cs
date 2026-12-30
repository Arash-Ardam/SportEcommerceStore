using SharedKernel;
using VenueApplication.DTOs;
using VenueApplication.DTOs.Queries;
using VenueApplication.Services;

namespace VenueApplication;

public sealed class VenueQueriesHandler(IVenueQueryService queryService)
{
	public Task<AggregateApplicationResult<VenueInfoDto>> GetInfoAsync(Guid venueId, CancellationToken cancellationToken)
	{
		return ApplicationExecutor.ExecuteAsync(async (ct) =>
		{
			if (venueId == Guid.Empty)
				return AggregateApplicationResult<VenueInfoDto>.ToValidationError("INVALID_ID", "شناسه وارد شده نامعتبر است");

			var venueInfo = await queryService.GetInfoAsync(venueId, ct);
			if (venueInfo is null)
				return AggregateApplicationResult<VenueInfoDto>.ToNotFound("VENUE_NOT_FOUND", "باشگاه با شناسه وارد شده یافت نشد");

			return AggregateApplicationResult<VenueInfoDto>.ToSuccess(venueInfo, string.Empty);
		},
		cancellationToken: cancellationToken);
	}

	// FOR SUPERADMIN
	public Task<AggregateApplicationResult<VenueFullInfoDto>> GetFullInfoAsync(Guid venueId, CancellationToken cancellationToken)
	{
		return ApplicationExecutor.ExecuteAsync(async (ct) =>
		{
			if (venueId == Guid.Empty)
				return AggregateApplicationResult<VenueFullInfoDto>.ToValidationError("INVALID_ID", "شناسه وارد شده نامعتبر است");

			var venueFullInfo = await queryService.GetFullInfoAsync(venueId, ct);
			if (venueFullInfo is null)
				return AggregateApplicationResult<VenueFullInfoDto>.ToNotFound("VENUE_NOT_FOUND", "باشگاه با شناسه وارد شده یافت نشد");
			
			return AggregateApplicationResult<VenueFullInfoDto>.ToSuccess(venueFullInfo, string.Empty);
		},
		cancellationToken: cancellationToken);
	}

	// FOR RELATED VENUE ADMIN
	public Task<AggregateApplicationResult<VenueFullInfoDto>> GetFullInfoAsync(Guid venueId,string userId, CancellationToken cancellationToken)
	{
		return ApplicationExecutor.ExecuteAsync(async (ct) =>
		{
			if (venueId == Guid.Empty)
				return AggregateApplicationResult<VenueFullInfoDto>.ToValidationError("INVALID_ID", "شناسه وارد شده نامعتبر است");

			if (string.IsNullOrWhiteSpace(userId))
				return AggregateApplicationResult<VenueFullInfoDto>.ToValidationError("INVALID_ADMIN_ID", "شناسه ادمین وارد شده نامعتبر است");

			var venueFullInfo = await queryService.GetFullInfoAsync(venueId, ct);
			if (venueFullInfo is null)
				return AggregateApplicationResult<VenueFullInfoDto>.ToNotFound("VENUE_NOT_FOUND", "باشگاه با شناسه وارد شده یافت نشد");

			if(!venueFullInfo.Admins.Any(admin => admin.UserId == userId.Trim()))
				return AggregateApplicationResult<VenueFullInfoDto>.ToInvariantError("ADMIN_ACCESS_DENIED", "کاربر وارد شده در نقش ادمین دسترسی به این باشگاه ندارد");

			return AggregateApplicationResult<VenueFullInfoDto>.ToSuccess(venueFullInfo, string.Empty);
		},
		cancellationToken: cancellationToken);
	}

	
	public Task<AggregateApplicationResult<PagedData<VenueInfoDto>>> SearchAsync(VenueSearchDto searchDto, CancellationToken cancellationToken)
	{
		return ApplicationExecutor.ExecuteAsync(async (ct) =>
		{
			var venueFullInfo = await queryService.SearchAsync(searchDto, ct);

			return AggregateApplicationResult<PagedData<VenueInfoDto>>.ToSuccess(venueFullInfo, string.Empty);
		},
		cancellationToken: cancellationToken);
	}

	public Task<AggregateApplicationResult<PagedData<VenueAdminDto>>> SearchAdminsAsync(Guid venueId,SearchVenueAdminsDto searchDto, CancellationToken cancellationToken)
	{
		return ApplicationExecutor.ExecuteAsync(async (ct) =>
		{
			if (venueId == Guid.Empty)
				return AggregateApplicationResult<PagedData<VenueAdminDto>>.ToValidationError("INVALID_ID", "شناسه وارد شده نامعتبر است");

			if(! await queryService.AnyAsync(venueId,ct))
				return AggregateApplicationResult<PagedData<VenueAdminDto>>.ToNotFound("VENUE_NOT_FOUND", "باشگاه با شناسه وارد شده یافت نشد");

			var venueAdmins = await queryService.SearchAdminsAsync(venueId, searchDto, ct);

			return AggregateApplicationResult<PagedData<VenueAdminDto>>.ToSuccess(venueAdmins, string.Empty);
		},
		cancellationToken: cancellationToken);
	}
}
