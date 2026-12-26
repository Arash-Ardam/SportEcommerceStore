using SharedKernel;

namespace WalletDomain.WithdrawalRequests.Events;

public record WithdrawalRequestPaidEvent(Guid RequestId, Guid WalletId, long Amount, DateTimeOffset RequestedAt) : AggregateEvent;

