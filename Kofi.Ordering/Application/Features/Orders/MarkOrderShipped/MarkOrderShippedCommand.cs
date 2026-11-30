namespace Kofi.Ordering.Application.Features.Orders.MarkOrderShipped;

public record MarkOrderShippedCommand
{
    public Guid Id { get; init; }
}
