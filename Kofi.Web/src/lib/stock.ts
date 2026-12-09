// The listing knows the stock the warehouse last announced; until it has
// heard, and in the detail while the warehouse does not answer, the stock is
// unknown. Unknown is not sold out: the order is allowed and the reservation
// decides, so a cart line gets a generous limit.
export const UNKNOWN_STOCK_LIMIT = 99

export const stockOf = (quantity: number | string | null | undefined) =>
  quantity == null ? null : Number(quantity)
