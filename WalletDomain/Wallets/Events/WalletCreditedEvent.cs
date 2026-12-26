using SharedKernel;

namespace WalletDomain.Wallets.Events
{
	public record WalletCreditedEvent(Guid WalletId,string Reference,long Amount) : AggregateEvent;
}
