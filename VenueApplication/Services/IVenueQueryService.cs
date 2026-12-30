using SharedKernel;
using VenueApplication.DTOs;
using VenueApplication.DTOs.Queries;

namespace VenueApplication.Services;

public interface IVenueQueryService
{
	Task<VenueInfoDto?> GetInfoAsync(Guid venueId, CancellationToken cancellationToken);
	Task<VenueFullInfoDto?> GetFullInfoAsync(Guid venueId, CancellationToken cancellationToken);
	Task<PagedData<VenueInfoDto>> SearchAsync(VenueSearchDto searchDto, CancellationToken cancellationToken);
	Task<PagedData<VenueAdminDto>> SearchAdminsAsync(Guid venueId, SearchVenueAdminsDto SearchAdminsDto, CancellationToken cancellationToken);
	Task<bool> AnyAsync(Guid venueId, CancellationToken cancellationToken);
}
