namespace VenueApplication.DTOs.Commands;

public record AdminStatusDto(Guid VenueId, string UserId, bool Status);

public record AdminsStatusDto(Guid VenueId, bool Status);
