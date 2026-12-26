using SharedKernel;

namespace BookingDomain.BookableSessions
{
	public static class BookableSessionErrors
	{
		public static DomainException InvalidSessionTime() => DomainException.Build("BookableSessionDomain.InvalidSessionTime", "زمان سانس نامعتبر است");
		public static DomainException InvalidAdmissionPolicyAge() => DomainException.Build("BookableSessionDomain.InvalidAdmissionPolicyAge", "سن مجاز برای ورود به سانس نامعتبر است");
		public static DomainException InvalidPricingPolicy() => DomainException.Build("BookableSessionDomain.InvalidPricingPolicy", "سیاست قیمت‌گذاری نامعتبر است");
		public static DomainException InvalidBookingId() => DomainException.Build("BookableSessionDomain.InvalidBookingId", "شناسه رزرو نامعتبر است");
		public static DomainException InvalidUserId() => DomainException.Build("BookableSessionDomain.InvalidUserId", "شناسه کاربر نامعتبر است");
		public static DomainException InvalidSessionId() => DomainException.Build("BookableSessionDomain.InvalidSessionId", "شناسه سانس نامعتبر است");
		public static DomainException InvalidVenueId() => DomainException.Build("BookableSessionDomain.InvalidVenueId", "شناسه باشگاه نامعتبر است");
		public static DomainException InvalidHoldTime() => DomainException.Build("BookableSessionDomain.InvalidHoldTime", "زمان پیش سفارش بلیت معتبر نیست");
		public static DomainException FullCapacity() => DomainException.Build("BookableSessionDomain.FullCapacity", "ظرفیت سانس پر شده است");
		public static DomainException InvalidStatus() => DomainException.Build("BookableSessionDomain.InvalidStatus", "سانس غیر فعال است");
		public static Exception DuplicateHoldRequest() => DomainException.Build("BookableSessionDomain.DuplicateHoldRequest", "درخواست رزرو تکراری است");
		public static DomainException InvalidSeatId() => DomainException.Build("BookableSessionDomain.InvalidSeatId", "شناسه بلیت نامعتبر است");
		public static DomainException SeatNotFound() => DomainException.Build("BookableSessionDomain.SeatNotFound", "بلیت مد نظر یافت نشد");
		public static DomainException InvalidConfirmTime() => DomainException.Build("BookableSessionDomain.InvalidConfirmTime", "بلیت مد نظر برای تایید منقضی شده است");
		public static DomainException InvalidConfirmStatus() => DomainException.Build("BookableSessionDomain.InvalidConfirmStatus", "تنها بلیت در انتظار می تواند تایید شود");
		public static DomainException InvalidReleaseStatus() => DomainException.Build("BookableSessionDomain.InvalidReleaseStatus", "تنها بلیت در حال انتظار و یا تایید شده میتواند پس داده شود");
		public static DomainException InvalidCancelTime() => DomainException.Build("BookableSessionDomain.InvalidCancelTime", "تنها قبل از شروع سانس می توان بلیت را لغو کرد");
		public static DomainException InvalidCapacity() => DomainException.Build("BookableSessionDomain.InvalidCapacity", "ظرفیت نامعتبر است");
		public static DomainException CapacityLessThanOccupiedSeats() => DomainException.Build("BookableSessionDomain.CapacityLessThanOccupiedSeats", "ظرفیت کمتر از تعداد بلیت‌های اشغال شده است");
	}
}
