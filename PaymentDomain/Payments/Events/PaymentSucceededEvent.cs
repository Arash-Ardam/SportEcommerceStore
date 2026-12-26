using SharedKernel;
namespace PaymentDomain.Payments.Events;

public record PaymentSucceededEvent(Guid PaymentId,Guid BookingId, string UserId, long Amount, string TrackingCode, DateTimeOffset CompletedAt) : AggregateEvent;
