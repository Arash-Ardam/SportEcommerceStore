using SharedKernel;
namespace PaymentDomain.Payments.Events;

public record PaymentExpiredEvent  (Guid PaymentId,Guid BookingId, string UserId, DateTimeOffset Time) : AggregateEvent;