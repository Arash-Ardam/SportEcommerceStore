using SharedKernel;

namespace WalletDomain.WithdrawalRequests.Events;

public record WithdrawalRequestSubmittedEvent(Guid RequestId,Guid WalletId,long Amount,DateTimeOffset RequestedAt) : AggregateEvent;

