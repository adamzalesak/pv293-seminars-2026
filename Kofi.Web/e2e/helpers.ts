import { expect, type APIRequestContext, type Page } from '@playwright/test'

export async function signIn(page: Page, email: string, password: string) {
  await page.goto('/login')
  await page.getByLabel('E-mail').fill(email)
  await page.getByLabel('Password').fill(password)
  await page.getByRole('button', { name: 'Sign in' }).click()
  await expect(page).not.toHaveURL(/\/login/)
}

export async function authHeader(request: APIRequestContext, email: string, password: string) {
  const login = await request.post('/api/auth/login', { data: { email, password } })
  return { Authorization: `Bearer ${(await login.json()).accessToken}` }
}

// Petra subscribes with the first delivery today and authorises her card at
// the payment provider; activation then starts the first delivery, which
// becomes a paid order a few seconds later.
export async function activeSubscription(request: APIRequestContext) {
  const petra = await authHeader(request, 'petra@example.com', 'Customer123!')
  const kolumbie = (await (await request.get('/api/search/products?search=Huila')).json()).items[0]
  const created = await request.post('/api/subscriptions', {
    headers: petra,
    data: { productId: kolumbie.id, quantity: 1, intervalDays: 14, firstDeliveryOn: today() },
  })
  expect(created.ok()).toBeTruthy()
  const { id } = await created.json()
  // The card is Petra's, saved in Ordering; the subscription is activated against it.
  const setup = await (await request.post('/api/payment-card/setup', { headers: petra })).json()
  const gateway = new URL(setup.redirectUrl).origin
  expect((await request.post(`${gateway}/setups/${setup.setupId}/approve`)).ok()).toBeTruthy()
  expect((await request.get(`/api/payment-card/return?setupId=${setup.setupId}`)).ok()).toBeTruthy()
  const activated = await request.post(`/api/subscriptions/${id}/activate`, { headers: petra })
  expect((await activated.json()).status).toBe('Active')
  return id as string
}

// A new product starts with an empty shelf; Warehouse creates it a moment
// after the product, so the first restock may have to wait for it.
export async function restock(request: APIRequestContext, name: string, quantity: number) {
  const admin = await authHeader(request, 'admin@kofi.test', 'Admin123!')
  // The search index lists a new product a moment after Catalog has it.
  let product: { id: string } | undefined
  await expect(async () => {
    const found = await (await request.get(`/api/search/products?includeInactive=true&search=${encodeURIComponent(name)}`, { headers: admin })).json()
    product = found.items.find((p: { name: string }) => p.name === name)
    expect(product).toBeDefined()
  }).toPass({ timeout: 15_000 })
  await expect(async () => {
    const response = await request.post(`/api/products/${product!.id}/restock`, { headers: admin, data: { quantity, unitCost: 6 } })
    expect(response.status()).toBe(204)
  }).toPass({ timeout: 15_000 })
}

export function today() {
  const d = new Date()
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}
