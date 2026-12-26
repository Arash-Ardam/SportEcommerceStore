using SharedKernel;

namespace WalletDomain.Wallets.Events
{
	public record WalletDebitedEvent(Guid WalletId, string Reference, long Amount) : AggregateEvent;
}
