using SharedKernel;
using VenueDomain.Venues.ValueObjects;

namespace VenueDomain.Venues
{
	public static class VenueErrorCodes
	{
		public const string NullVenueName = "NULL_VENUE_NAME";
		public const string InvalidVenueName = "INVALID_VENUE_NAME";
		public const string InvalidVenueStatusTransition = "INVALID_VENUE_STATUS_TRANSITION";

		public const string DuplicateFacility = "DUPLICATE_FACILITY";
		public const string FacilityNotFound = "FACILITY_NOT_FOUND";
		public const string InvalidFacilityTitle = "INVALID_FACILITY_TITLE";

		public const string AdminNullUserId = "ADMIN_NULL_USER_ID";
		public const string DuplicateAdmin = "DUPLICATE_ADMIN";
		public const string AdminNotFound = "ADMIN_NOT_FOUND";
		public const string AdminRemoveLimit = "ADMIN_LIMIT";

		public const string InvalidAddress = "INVALID_ADDRESS";
		public const string InvalidPostalCode = "INVALID_POSTAL_CODE";

		public const string InvalidLocation = "INVALID_LOCATION";
		public const string InvalidLatitude = "INVALID_LATITUDE";
		public const string InvalidLongitude = "INVALID_LONGITUDE";

		public const string AdminAccessDenied = "ADMIN_ACCESS_DENIED";

		public const string AdminNullFirstName = "ADMIN_NULL_FIRSTNAME";
		public const string AdminNullLastName = "ADMIN_NULL_LASTNAME";
	}

	public static class VenueErrors
	{
		public static DomainException NullVenueName() =>
			DomainException.Build(
				VenueErrorCodes.NullVenueName,
				"عنوان باشگاه نباید خالی باشد.");

		public static DomainException InvalidVenueName() =>
			DomainException.Build(
				VenueErrorCodes.InvalidVenueName,
				$"عنوان باشگاه نباید بیشتر از {Venue.NameMaxLength} کاراکتر باشد.");

		public static DomainException InvalidVenueStatusTransition(
			VenueStatus currentStatus,
			VenueStatus newStatus) =>
			DomainException.Build(
				VenueErrorCodes.InvalidVenueStatusTransition,
				$"تغییر وضعیت باشگاه از {currentStatus} به {newStatus} ممکن نیست.");

		public static DomainException DuplicateFacility(string facilityTitle) =>
			DomainException.Build(
				VenueErrorCodes.DuplicateFacility,
				$"امکانات با عنوان {facilityTitle} قبلاً اضافه شده است.");

		public static DomainException FacilityNotFound(string facilityTitle) =>
			DomainException.Build(
				VenueErrorCodes.FacilityNotFound,
				$"امکانات با عنوان {facilityTitle} یافت نشد.");

		public static DomainException InvalidFacilityTitle() =>
			DomainException.Build(
				VenueErrorCodes.InvalidFacilityTitle,
				"عنوان امکانات نباید خالی باشد.");

		public static DomainException AdminNullUserId() =>
			DomainException.Build(
				VenueErrorCodes.AdminNullUserId,
				"شناسه‌ی کاربری ادمین نباید خالی باشد.");

		public static DomainException AdminAccessDenied()=>
			DomainException.Build(
				VenueErrorCodes.AdminAccessDenied,
				"ادمین مورئ نظر مجوز دسترسی به باشگاه را ندارد");

		public static DomainException DuplicateAdmin(string userId) =>
			DomainException.Build(
				VenueErrorCodes.DuplicateAdmin,
				$"ادمین با شناسه کاربری '{userId}' قبلاً اضافه شده است.");

		public static DomainException DuplicateAdmin(string firstname, string lastName) =>
			DomainException.Build(
				VenueErrorCodes.DuplicateAdmin,
				$"ادمین با نام  '{firstname} { lastName}' قبلاً اضافه شده است.");

		public static DomainException AdminNotFound(string userId) =>
			DomainException.Build(
				VenueErrorCodes.AdminNotFound,
				$"ادمین با شناسه کاربری '{userId}' یافت نشد.");

		public static DomainException AdminRemoveLimit() =>
			DomainException.Build(
				VenueErrorCodes.AdminRemoveLimit,
				"باشگاه باید حداقل یک ادمین داشته باشد.");

		public static DomainException InvalidAddress() =>
			DomainException.Build(
				VenueErrorCodes.InvalidAddress,
				"آدرس وارد شده معتبر نمی‌باشد.");

		public static DomainException InvalidPostalCode() =>
			DomainException.Build(
				VenueErrorCodes.InvalidPostalCode,
				"کد پستی باید ۱۰ رقم باشد.");

		public static DomainException InvalidLocation() =>
			DomainException.Build(
				VenueErrorCodes.InvalidLocation,
				"موقعیت جغرافیایی الزامی است.");

		public static DomainException InvalidLatitude() =>
			DomainException.Build(
				VenueErrorCodes.InvalidLatitude,
				"عرض جغرافیایی وارد شده معتبر نمی‌باشد.");

		public static DomainException InvalidLongitude() =>
			DomainException.Build(
				VenueErrorCodes.InvalidLongitude,
				"طول جغرافیایی وارد شده معتبر نمی‌باشد.");

		internal static DomainException AdminNullFirstName() =>
			DomainException.Build(
				VenueErrorCodes.AdminNullFirstName,
				"نام ادمین نباید خالی باشد.");

		internal static DomainException AdminNullLastName() =>
			DomainException.Build(
				VenueErrorCodes.AdminNullLastName,
				"نام خانوادگی ادمین نباید خالی باشد");
	}
}