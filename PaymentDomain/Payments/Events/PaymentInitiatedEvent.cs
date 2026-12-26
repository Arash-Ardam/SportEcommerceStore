using PaymentDomain.Payments.ValueObjects;
using SharedKernel;
namespace PaymentDomain.Payments.Events;

public record PaymentInitiatedEvent(Guid PaymentId,Guid BookingId, string UserId,PaymentMethod Method, DateTimeOffset CreatedAt) : AggregateEvent;
