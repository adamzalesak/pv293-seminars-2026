import { expect, test } from '@playwright/test'

test('a customer finds coffee without accents and narrows it by origin and stock', async ({ page }) => {
  await page.goto('/?q=mleta')
  await expect(page.getByRole('link', { name: 'Etiopie Yirgacheffe mletá 250 g' })).toBeVisible()

  await page.goto('/')
  const filters = page.getByLabel('Filters')
  await filters.getByRole('button', { name: /^Keňa/ }).click()
  await expect(page).toHaveURL(/origin=/)
  await expect(page.getByRole('article')).toHaveCount(3)
  await expect(page.getByRole('link', { name: 'Keňa Nyeri AA 250 g' })).toBeVisible()

  await filters.getByRole('button', { name: /^In stock/ }).click()
  await expect(page).toHaveURL(/inStock=true/)
  await expect(page.getByRole('article')).toHaveCount(2)
  await expect(page.getByText('Out of stock')).toHaveCount(0)
})
