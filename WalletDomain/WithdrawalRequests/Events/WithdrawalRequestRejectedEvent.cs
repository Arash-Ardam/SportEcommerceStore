using SharedKernel;

namespace WalletDomain.WithdrawalRequests.Events;

public record WithdrawalRequestRejectedEvent(Guid RequestId, Guid WalletId, long Amount, DateTimeOffset RequestedAt,string Reason) : AggregateEvent;

