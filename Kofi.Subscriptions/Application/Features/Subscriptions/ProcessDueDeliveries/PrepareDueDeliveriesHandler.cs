using Wolverine.Attributes;

namespace Kofi.Subscriptions.Application.Features.Subscriptions.ProcessDueDeliveries;

// The daily run, started by Wolverine instead of a cron job outside the
// application. Every delivery gets its own transaction inside the processor,
// so this handler needs none of its own.
[NonTransactional]
public static class PrepareDueDeliveriesHandler
{
    public static Task Handle(PrepareDueDeliveries message, DueDeliveryProcessor processor, CancellationToken ct) =>
        processor.Run(ct);
}
