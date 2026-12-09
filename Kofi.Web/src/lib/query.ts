import type { QueryClient } from '@tanstack/react-query'

// The search index shows a change about a second after the owner made it,
// so the product listing is asked once more after that.
const SEARCH = '/search/products'
const INDEX_DELAY_MS = 1500

// Orval keys queries by URL (`/orders`, `/orders/{id}`, …). Invalidating by
// prefix refreshes a list together with every detail under it.
export function invalidate(queryClient: QueryClient, ...prefixes: string[]) {
  const refresh = () =>
    queryClient.invalidateQueries({
      predicate: (q) => prefixes.some((p) => String(q.queryKey[0]).startsWith(p)),
    })
  if (prefixes.includes(SEARCH)) {
    setTimeout(refresh, INDEX_DELAY_MS)
  }
  return refresh()
}
