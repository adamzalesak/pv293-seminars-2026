using System.Text;
using Kofi.Ordering.Application.Features.Orders.GetOrders;
using Wolverine;

namespace Kofi.Ordering.Application.Features.Orders.ExportOrders;

public static class ExportOrdersHandler
{
    public static async Task<string> Handle(ExportOrdersQuery query, IMessageBus bus, CancellationToken ct)
    {
        var list = await bus.InvokeAsync<List<OrderSummary>>(new GetOrdersQuery { From = query.From, SortBy = "date" }, ct);

        var csv = new StringBuilder();
        csv.AppendLine("Id;Customer;Status;CreatedAt;Total");

        foreach (var order in list)
        {
            csv.AppendLine($"{order.Id};{order.CustomerName};{order.Status};{order.CreatedAt};{order.Total}");
        }

        return csv.ToString();
    }
}
