using Kofi.Common.Domain;
using Kofi.Common.Services;
using Kofi.Ordering.Application.Persistence;

namespace Kofi.Ordering.Application.Features.Customers.StartPaymentCardChange;

// The customer authorises the card that every delivery of their
// subscriptions is charged to, the first one or a new one.
public static class StartPaymentCardChangeHandler
{
    public static async Task<StartPaymentCardChangeResponse> Handle(StartPaymentCardChangeCommand command,
        OrderingDbContext db, IPaymentGatewayClient payments, ICurrentUser user, CancellationToken ct)
    {
        var customer = await db.Customers.FindAsync([user.CustomerId ?? Guid.Empty], ct)
                       ?? throw new DomainRuleException("Only a signed-in customer can change their card");

        var setup = await payments.CreateCardSetup(PaymentCardReference.For(customer.Id), command.ReturnUrl, Guid.NewGuid().ToString());
        return new StartPaymentCardChangeResponse { SetupId = setup.SetupId, RedirectUrl = setup.RedirectUrl };
    }
}
