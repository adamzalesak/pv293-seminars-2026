import { postPaymentCardSetup } from '@/api/generated/endpoints'

const activateAfterCard = 'kofi.activate-after-card'

// The card is the customer's, for every subscription. The provider asks them
// to authorise it on its own page and sends them back to /payment-card/return.
export async function changeCard() {
  const setup = await postPaymentCardSetup()
  window.location.assign(setup.redirectUrl!)
}

// A new subscription waits for a card: once it is saved, the return page
// activates the subscription.
export async function authoriseCard(subscriptionId: string) {
  try {
    sessionStorage.setItem(activateAfterCard, subscriptionId)
  } catch {
    // Without storage the customer activates from the subscription page.
  }
  await changeCard()
}

export function takeSubscriptionToActivate() {
  try {
    const id = sessionStorage.getItem(activateAfterCard)
    sessionStorage.removeItem(activateAfterCard)
    return id
  } catch {
    return null
  }
}
