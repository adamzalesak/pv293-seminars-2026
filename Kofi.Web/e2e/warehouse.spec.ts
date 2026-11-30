import { expect, test } from '@playwright/test'
import { signIn } from './helpers'

test('an administrator restocks at a purchase price and sees the stock value', async ({ page }) => {
  await signIn(page, 'admin@kofi.test', 'Admin123!')
  await page.goto('/admin/products')
  await page.getByRole('button', { name: 'Actions for Kolumbie Huila 250 g' }).click()
  await page.getByRole('menuitem', { name: 'Restock' }).click()
  await page.getByLabel('Units to add').fill('5')
  await page.getByLabel('Purchase price per unit (EUR)').fill('6.40')
  await page.getByRole('button', { name: 'Add stock' }).click()
  await expect(page.getByText('Stock added')).toBeVisible()

  await page.getByRole('link', { name: 'Stock value' }).click()
  await expect(page.getByRole('row', { name: /Kolumbie Huila 250 g/ })).toBeVisible()
  await expect(page.getByText(/^Total at/)).toBeVisible()

  await page.goto('/admin/products')
  await page.getByRole('button', { name: 'Actions for Kolumbie Huila 250 g' }).click()
  await page.getByRole('menuitem', { name: 'Sold-out history' }).click()
  await expect(page.getByRole('dialog').getByText('Never sold out.')).toBeVisible()
})
