using SharedKernel;

namespace WalletDomain.Wallets.Events;

public record WalletOpenedEvent(Guid WalletId, string OwnerId) : AggregateEvent;

