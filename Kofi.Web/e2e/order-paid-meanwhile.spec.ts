import { expect, test } from '@playwright/test'
import { signIn } from './helpers'

// A subscription delivery is New for a moment before the saved card pays for
// it. A customer who clicks Pay in that moment sees the order as it is now.
test('an order paid meanwhile shows as paid after a failed payment', async ({ page }) => {
  const id = '00000000-0000-0000-0000-00000000beef'
  let status = 'New'
  await page.route(`**/api/orders/${id}`, (r) =>
    r.fulfill({
      json: {
        id,
        status,
        createdAt: new Date().toISOString(),
        customerName: 'Petra Nováková',
        street: 'Kounicova 12',
        city: 'Brno',
        zip: '60200',
        items: [{ id: 'line', productName: 'Etiopie Yirgacheffe 250 g', quantity: 2, unitPrice: 12.5 }],
        itemsTotal: 25,
        discount: 0,
        shipping: 4.99,
        total: 29.99,
        couponCode: null,
      },
    }),
  )
  await page.route(`**/api/orders/${id}/pay`, (r) => {
    status = 'Paid'
    return r.fulfill({ status: 400, json: { title: 'Request cannot be processed', status: 400, detail: 'Only new orders can be paid' } })
  })

  await signIn(page, 'petra@example.com', 'Customer123!')
  await page.goto(`/orders/${id}`)
  await page.getByRole('button', { name: /Pay/ }).click()

  await expect(page.getByText('Paid', { exact: true })).toBeVisible()
  await expect(page.getByRole('button', { name: /Pay/ })).toHaveCount(0)
  await expect(page.getByText('Only new orders can be paid')).toHaveCount(0)
})
