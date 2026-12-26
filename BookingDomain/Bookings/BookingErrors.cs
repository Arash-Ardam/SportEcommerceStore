using SharedKernel;

namespace BookingDomain.Bookings
{
	public static class BookingErrors
	{
		internal static DomainException InvalidBookingId() => DomainException.Build("BookingDomain.InvalidBookingId", "شناسه سفارش نامعتبر است");
		public static DomainException InvalidSessionId() => DomainException.Build("BookingDomain.InvalidSessionId", "شناسه سانس نامعتبر است");
		public static DomainException InvalidVenueId() => DomainException.Build("BookingDomain.InvalidVenueId", "شناسه باشگاه نامعتبر است");
		public static DomainException InvalidSeatId() => DomainException.Build("BookingDomain.InvalidSeatId", "شناسه صندلی نامعتبر است");
		public static DomainException InvalidUserId() => DomainException.Build("BookingDomain.InvalidUserId", "شناسه کاربر نامعتبر است");
		public static DomainException InvalidPrice() => DomainException.Build("BookingDomain.InvalidPrice", "قیمت نامعتبر است");
		public static DomainException InvalidHoldExpiresAt() => DomainException.Build("BookingDomain.InvalidHoldExpiresAt", "تاریخ انقضا نامعتبر است");
		public static DomainException InvalidStartsAt() => DomainException.Build("BookingDomain.InvalidStartsAt", "تاریخ شروع سانس نامعتبر است");
		public static DomainException InvalidEndsAt() => DomainException.Build("BookingDomain.InvalidEndsAt", "تاریخ پایان سانس نامعتبر است");
		public static DomainException InvalidPaymentId() => DomainException.Build("BookingDomain.InvalidPaymentId", "شناسه پرداخت نامعتبر است");
		public static DomainException InvalidTrackingCode() => DomainException.Build("BookingDomain.InvalidTrackingCode", "کد رهگیری نامعتبر است");
		public static DomainException InvalidConfirmStatus() => DomainException.Build("BookingDomain.InvalidConfirmStatus", "تنها درخواست های در انتظار می توانند تایید شوند");
		public static DomainException InvalidExpireStatus() => DomainException.Build("BookingDomain.InvalidExpireStatus", "تنها درخواست در انتظار قابل منقضی شدن است");
		public static DomainException HoldNotExpired() => DomainException.Build("BookingDomain.HoldNotExpired", "زمان انقضای درخواست هنوز فرا نرسیده است");
		public static DomainException InvalidCancellationStatus() => DomainException.Build("BookingDomain.InvalidCancellationStatus", "تنها بلیت های درحال انتظار یا تایید شده قابل لغو هستند");
		public static DomainException CancellationDeadlinePassed() => DomainException.Build("BookingDomain.CancellationDeadlinePassed", "زمان لغو درخواست منقضی شده است و نمی توان درخواست را لغو کرد");
		public static DomainException InvalidCheckInStatus() => DomainException.Build("BookingDomain.InvalidCheckInStatus", "تنها بلیت های تایید شده قابل تایید ورود هستند");
		public static DomainException InvalidVenue() => DomainException.Build("BookingDomain.InvalidVenue", "استخر مد نظر نامعتبر است");
		public static DomainException InvalidCheckInTime() => DomainException.Build("BookingDomain.InvalidCheckInTime", "رمان ثبت ورود ناعتبر است");
		public static DomainException InvalidNoShowStatus() => DomainException.Build("BookingDomain.InvalidNoShowStatus", "زمان ثبت عدم حضور نامعتبر است");
		public static DomainException SessionNotEnded() => DomainException.Build("BookingDomain.SessionNotEnded", "سانس هنوز پایان نیافته است");

	}
}
