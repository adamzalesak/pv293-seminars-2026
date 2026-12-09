import { expect, test } from '@playwright/test'
import { restock, signIn } from './helpers'

test('an administrator adds, edits, prices, withdraws and restores a product', async ({ page, request }) => {
  const name = `Test Kenya AA ${Date.now()}`
  await signIn(page, 'admin@kofi.test', 'Admin123!')
  try {
    await page.goto('/admin/products')
    await page.getByRole('button', { name: 'New product' }).click()
    await page.getByLabel('Name').fill(name)
    await page.getByLabel('Price (EUR)').fill('14.20')
    await page.getByLabel('Origin', { exact: true }).fill('Keňa')
    await page.getByRole('button', { name: 'Add product' }).click()
    await expect(page.getByRole('row', { name: new RegExp(name) })).toBeVisible()
    await expect(page.getByRole('row', { name: new RegExp(name) })).toContainText('Draft')
    await page.getByRole('button', { name: `Actions for ${name}` }).click()
    await page.getByRole('menuitem', { name: 'Resume selling' }).click()
    await expect(page.getByRole('row', { name: new RegExp(name) })).toContainText('Active')

    await page.getByRole('button', { name: `Actions for ${name}` }).click()
    await page.getByRole('menuitem', { name: 'Change price' }).click()
    await page.getByLabel('New price (EUR)').fill('15.80')
    await page.getByRole('button', { name: 'Change price' }).click()
    await expect(page.getByRole('row', { name: new RegExp(name) })).toContainText('€15.80')

    await page.getByRole('button', { name: `Actions for ${name}` }).click()
    await page.getByRole('menuitem', { name: 'Edit details' }).click()
    await page.getByLabel('Description').fill('Washed, blackcurrant and tomato')
    await page.getByRole('button', { name: 'Save changes' }).click()
    await expect(page.getByRole('dialog')).toBeHidden()

    await page.getByRole('button', { name: `Actions for ${name}` }).click()
    await page.getByRole('menuitem', { name: 'Stop selling' }).click()
    await page.getByRole('alertdialog').getByRole('button', { name: 'Stop selling' }).click()
    await expect(page.getByRole('row', { name: new RegExp(name) })).toContainText('Off sale')
    await page.getByRole('button', { name: `Actions for ${name}` }).click()
    await page.getByRole('menuitem', { name: 'Resume selling' }).click()
    await expect(page.getByRole('row', { name: new RegExp(name) })).not.toContainText('Off sale')

    await page.goto(`/?q=${encodeURIComponent(name)}`)
    await expect(page.getByRole('heading', { name })).toBeVisible()
    // The search matches other test products too; this one's tile has the price.
    await expect(page.getByRole('article').filter({ hasText: name }).getByText('€15.80')).toBeVisible()
    await page.getByRole('link', { name }).click()
    await expect(page.getByText('Washed, blackcurrant and tomato')).toBeVisible()
  } finally {
    // Leave the catalogue as the seed made it, whatever happened above.
    const login = await request.post('/api/auth/login', { data: { email: 'admin@kofi.test', password: 'Admin123!' } })
    const { accessToken } = await login.json()
    const found = await (await request.get(`/api/search/products?search=${encodeURIComponent(name)}`)).json()
    // Fuzzy search finds seeded coffee too (Kenya ~ Keňa); only this test's products go.
    for (const product of found.items.filter((p: { name: string }) => p.name.startsWith('Test Kenya AA'))) {
      await request.post(`/api/products/${product.id}/deactivate`, { headers: { Authorization: `Bearer ${accessToken}` } })
    }
  }
})

test('a customer cannot open the admin', async ({ page }) => {
  await signIn(page, 'petra@example.com', 'Customer123!')
  await page.goto('/admin')
  await expect(page.getByText('No access')).toBeVisible()
})

test('signing in is required for orders', async ({ page }) => {
  await page.goto('/orders')
  await expect(page).toHaveURL(/\/login\?redirect=/)
})

test('a token the API rejects sends the person back to sign in', async ({ page }) => {
  // Well-formed and not expired, but not signed by the shop.
  const payload = btoa(JSON.stringify({ email: 'petra@example.com', role: 'Customer', exp: Date.now() / 1000 + 3600 }))
  await page.addInitScript((token) => localStorage.setItem('kofi.token', token), `x.${payload}.x`)
  await page.goto('/orders')
  await expect(page).toHaveURL(/\/login\?redirect=/)
  await expect(page.getByText('Your session has ended')).toBeVisible()
})


test('sell-through keeps coffee purchasable but does not offer a new subscription', async ({ page, request }) => {
  const name = `Sell-through coffee ${Date.now()}`
  await signIn(page, 'admin@kofi.test', 'Admin123!')
  await page.goto('/admin/products')
  await page.getByRole('button', { name: 'New product' }).click()
  await page.getByLabel('Name', { exact: true }).fill(name)
  await page.getByLabel('Price (EUR)').fill('12.50')
  await page.getByLabel('Roasted on').fill('2026-11-01')
  await page.getByRole('button', { name: 'Add product' }).click()
  const row = page.getByRole('row', { name: new RegExp(name) })
  await expect(row).toContainText('Draft')
  await restock(request, name, 10)
  await page.getByRole('button', { name: `Actions for ${name}` }).click()
  await page.getByRole('menuitem', { name: 'Resume selling' }).click()
  await expect(row).toContainText('Active')
  await page.getByRole('button', { name: `Actions for ${name}` }).click()
  await page.getByRole('menuitem', { name: 'Sell remaining stock' }).click()
  await expect(row).toContainText('Sell-through')
  // The listing comes from the search index, a moment behind Catalog.
  let product: { id: string; canBeSold: boolean; canBeSubscribed: boolean } | undefined
  await expect(async () => {
    const data = await (await request.get(`/api/search/products?search=${encodeURIComponent(name)}`)).json()
    product = data.items.find((p: { name: string }) => p.name === name)
    expect(product?.canBeSubscribed).toBe(false)
  }).toPass({ timeout: 10_000 })
  expect(product!.canBeSold).toBe(true)
  await signIn(page, 'petra@example.com', 'Customer123!')
  await page.goto(`/products/${product!.id}`)
  await expect(page.getByRole('button', { name: 'Add to cart', exact: true })).toBeEnabled()
  await expect(page.getByText('Drinking this regularly?')).toBeHidden()
  await expect(page.getByRole('button', { name: 'Continue to card' })).toBeHidden()
})

test('an administrator moves a product to another shelf', async ({ page }) => {
  await signIn(page, 'admin@kofi.test', 'Admin123!')
  await page.goto('/admin/products')
  await page.getByRole('button', { name: 'Actions for Kolumbie Huila 250 g' }).click()
  await page.getByRole('menuitem', { name: 'Move to another shelf' }).click()
  await page.getByLabel('Shelf', { exact: true }).fill('B-04')
  await page.getByRole('button', { name: 'Move' }).click()
  await expect(page.getByText('Moved to another shelf')).toBeVisible()
})
