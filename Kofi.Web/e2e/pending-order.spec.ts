import { expect, test } from '@playwright/test'
import { signIn } from './helpers'

// While the warehouse is unreachable, a web order stays Pending. The API is
// stubbed for the order itself, so the test does not need the warehouse down.
test('an order the warehouse has not confirmed yet is placed, not rejected', async ({ page }) => {
  const id = '00000000-0000-0000-0000-00000000abcd'
  const order = {
    id,
    status: 'Pending',
    createdAt: new Date().toISOString(),
    items: [{ id: 'line', productName: 'Kolumbie Huila 250 g', quantity: 1, unitPrice: 9.9 }],
    itemsTotal: 9.9,
    discount: 0,
    shipping: 4.9,
    total: 14.8,
    couponCode: null,
  }
  await page.route('**/api/orders', (r) => (r.request().method() === 'POST' ? r.fulfill({ status: 201, json: { id } }) : r.continue()))
  await page.route(`**/api/orders/${id}`, (r) => r.fulfill({ json: order }))

  await signIn(page, 'petra@example.com', 'Customer123!')
  await page.goto('/?q=Huila')
  await page.getByRole('button', { name: 'Add Kolumbie Huila 250 g to cart' }).click()
  await page.getByRole('button', { name: /Cart, 1 item/ }).click()
  await page.getByRole('dialog').getByRole('button', { name: 'Go to checkout' }).click()
  await page.getByLabel('Full name').fill('Petra Nováková')
  await page.getByLabel('Street and number').fill('Kounicova 12')
  await page.getByLabel('City').fill('Brno')
  await page.getByLabel('Postcode').fill('602 00')
  await page.getByRole('button', { name: 'Place order and pay' }).click()

  await expect(page.getByText('Placing your order and checking the stock…')).toBeVisible()
  await expect(page.getByText('Nothing to check out')).toHaveCount(0)
  await expect(page.getByText('We’re still checking the stock')).toBeVisible({ timeout: 10_000 })
  await expect(page).toHaveURL(new RegExp(`/orders/${id}`))
  await expect(page.getByText('Checking stock', { exact: true })).toBeVisible()
  await expect(page.getByText('no longer in stock')).toHaveCount(0)
})
