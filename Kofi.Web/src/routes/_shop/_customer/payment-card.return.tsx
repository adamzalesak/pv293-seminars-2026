import { useQueryClient } from '@tanstack/react-query'
import { createFileRoute, Link } from '@tanstack/react-router'
import { CircleCheck, CircleX, Clock } from 'lucide-react'
import { useEffect, useState } from 'react'
import { z } from 'zod'
import {
  getGetPaymentCardQueryKey,
  getGetPaymentCardReturnQueryOptions,
  postSubscriptionsIdActivate,
  useGetPaymentCardReturn,
} from '@/api/generated/endpoints'
import { ErrorState } from '@/components/states'
import { Button } from '@/components/ui/button'
import { Empty, EmptyContent, EmptyDescription, EmptyHeader, EmptyMedia, EmptyTitle } from '@/components/ui/empty'
import { Spinner } from '@/components/ui/spinner'
import { takeSubscriptionToActivate } from '@/lib/authorise-card'
import { invalidate } from '@/lib/query'

// The provider sends the browser here after the customer authorised a card.
// The shop asks the provider what was authorised before it saves the card;
// a subscription that waited for it is activated next.
export const Route = createFileRoute('/_shop/_customer/payment-card/return')({
  validateSearch: z.object({ setupId: z.string() }),
  loaderDeps: ({ search }) => search,
  loader: ({ context, deps }) =>
    context.queryClient.prefetchQuery(getGetPaymentCardReturnQueryOptions(deps, confirmOnce)),
  component: PaymentCardReturn,
})

const confirmOnce = { query: { staleTime: Infinity, retry: false } }

function PaymentCardReturn() {
  const { setupId } = Route.useSearch()
  const queryClient = useQueryClient()
  const result = useGetPaymentCardReturn({ setupId }, confirmOnce)
  const [activated, setActivated] = useState<{ id: string; status: string } | null>(null)
  const [activationError, setActivationError] = useState<unknown>(null)

  useEffect(() => {
    if (!result.data) return
    queryClient.invalidateQueries({ queryKey: getGetPaymentCardQueryKey() })
    const subscriptionId = result.data.cardSetupStatus === 'Succeeded' ? takeSubscriptionToActivate() : null
    if (!subscriptionId) return
    postSubscriptionsIdActivate(subscriptionId)
      .then((a) => setActivated({ id: subscriptionId, status: a.status }))
      .catch(setActivationError)
      .finally(() => invalidate(queryClient, '/subscriptions', '/orders', '/products', '/search/products'))
  }, [result.data, queryClient])

  if (result.isPending) {
    return (
      <Empty className="py-20">
        <EmptyHeader>
          <EmptyMedia>
            <Spinner className="size-6" />
          </EmptyMedia>
          <EmptyTitle>Checking your card</EmptyTitle>
        </EmptyHeader>
      </Empty>
    )
  }
  if (result.isError) return <ErrorState error={result.error} />
  if (activationError) return <ErrorState error={activationError as Error} />

  const { cardSetupStatus, label } = result.data
  const view = activated
    ? { icon: <CircleCheck className="text-fresh" />, title: 'Subscription active', text: `Your card is saved. Each delivery is charged to ${label} when we prepare it.` }
    : cardSetupStatus === 'Succeeded'
      ? { icon: <CircleCheck className="text-fresh" />, title: 'Card saved', text: `Every delivery is now charged to ${label}.` }
      : cardSetupStatus === 'Declined'
        ? { icon: <CircleX className="text-destructive" />, title: 'Card not saved', text: 'Nothing was charged. Your previous card, if any, stays in place.' }
        : { icon: <Clock />, title: 'Card not saved yet', text: 'The authorisation wasn’t finished. Your previous card, if any, stays in place.' }

  return (
    <Empty className="border py-16">
      <EmptyHeader>
        <EmptyMedia className="[&_svg]:size-12">{view.icon}</EmptyMedia>
        <EmptyTitle className="text-2xl">{view.title}</EmptyTitle>
        <EmptyDescription>{view.text}</EmptyDescription>
      </EmptyHeader>
      <EmptyContent className="flex-row justify-center">
        <Button asChild>
          {activated ? (
            <Link to="/subscriptions/$subscriptionId" params={{ subscriptionId: activated.id }}>
              View subscription
            </Link>
          ) : (
            <Link to="/subscriptions">Your subscriptions</Link>
          )}
        </Button>
      </EmptyContent>
    </Empty>
  )
}
