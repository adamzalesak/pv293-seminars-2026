using Kofi.Common.Abstractions;
using Kofi.Common.Services;
using Kofi.Ordering.Application.Persistence;

namespace Kofi.Ordering.Application.Features.Customers.ConfirmPaymentCardChange;

// The provider sends the customer back; we ask it what was authorised and for
// whom, and only then replace the saved card. A declined setup keeps the old one.
public static class ConfirmPaymentCardChangeHandler
{
    public static async Task<ConfirmPaymentCardChangeResponse> Handle(ConfirmPaymentCardChangeCommand command,
        OrderingDbContext db, IPaymentGatewayClient payments, CancellationToken ct)
    {
        var setup = await payments.GetCardSetup(command.SetupId);

        var customerId = PaymentCardReference.CustomerOf(setup.Reference)
                         ?? throw new DomainRuleException("This card authorisation is not a card change");
        var customer = await db.Customers.FindAsync([customerId], ct) ?? throw new NotFoundException("Customer not found");

        if (setup.Status == CardSetupStatus.Succeeded)
        {
            customer.SavePaymentCard(setup.PaymentMethodToken!, setup.CardLabel);
        }

        return new ConfirmPaymentCardChangeResponse
        {
            CardSetupStatus = setup.Status.ToString(),
            Label = customer.PaymentCardLabel,
        };
    }
}
