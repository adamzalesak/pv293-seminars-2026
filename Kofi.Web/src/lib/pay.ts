import { getOrdersId, postOrdersIdPay } from '@/api/generated/endpoints'

// A web order is Pending until Warehouse reserves its goods; then it is New
// (ready to pay) or Rejected.
export async function settledOrder(orderId: string) {
  for (let attempt = 0; attempt < 50; attempt++) {
    const order = await getOrdersId(orderId)
    if (order.status !== 'Pending') return order
    await new Promise((resolve) => setTimeout(resolve, 200))
  }
  return getOrdersId(orderId)
}

// The provider takes the customer to its own page and later sends them back to
// /orders/{id}/payment-return on this site.
export async function payOrder(orderId: string) {
  const payment = await postOrdersIdPay(orderId)
  window.location.assign(payment.redirectUrl!)
}
