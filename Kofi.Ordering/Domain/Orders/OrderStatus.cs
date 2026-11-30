namespace Kofi.Ordering.Domain.Orders;

public enum OrderStatus
{
    New,
    Paid,
    Shipped,
    Cancelled,

    // A web order waits for Warehouse to put its goods aside; then it is New, or Rejected.
    Pending,
    Rejected
}
