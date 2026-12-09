import { createFileRoute } from '@tanstack/react-router'
import { useState } from 'react'
import { useGetSearchProducts, useGetWarehouseValuation } from '@/api/generated/endpoints'
import { PageTitle } from '@/components/page-title'
import { ErrorState } from '@/components/states'
import { Field, FieldDescription, FieldLabel } from '@/components/ui/field'
import { Input } from '@/components/ui/input'
import { Skeleton } from '@/components/ui/skeleton'
import { Table, TableBody, TableCell, TableFooter, TableHead, TableHeader, TableRow } from '@/components/ui/table'
import { formatDateTime, formatMoney } from '@/lib/format'

export const Route = createFileRoute('/admin/stock-value')({
  component: StockValue,
})

// What was in the warehouse and what it was worth at purchase prices, now or
// at any moment since the warehouse began recording its movements.
function StockValue() {
  const [at, setAt] = useState('')
  const valuation = useGetWarehouseValuation(at ? { at } : undefined)
  const products = useGetSearchProducts({ pageSize: 100, includeInactive: true })
  const names = new Map(products.data?.items.map((p) => [p.id, p.name]) ?? [])

  return (
    <>
      <PageTitle title="Stock value" />
      <Field className="mb-6 max-w-xs">
        <FieldLabel htmlFor="valuation-at">At</FieldLabel>
        <Input id="valuation-at" type="datetime-local" step={1} value={at} onChange={(e) => setAt(e.target.value)} />
        <FieldDescription>Empty for now. Valued at the weighted average purchase price.</FieldDescription>
      </Field>
      {valuation.isError ? (
        <ErrorState error={valuation.error} onRetry={() => valuation.refetch()} />
      ) : valuation.isPending ? (
        <Skeleton className="h-96 rounded-xl" />
      ) : (
        <div className="rounded-xl border">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Product</TableHead>
                <TableHead className="text-right">In stock</TableHead>
                <TableHead className="text-right">Average price</TableHead>
                <TableHead className="text-right">Value</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {valuation.data.lines.map((l) => (
                <TableRow key={l.productId}>
                  <TableCell>{names.get(l.productId) ?? l.productId}</TableCell>
                  <TableCell className="text-right tabular">{l.quantity}</TableCell>
                  <TableCell className="text-right tabular">{formatMoney(l.averageUnitCost)}</TableCell>
                  <TableCell className="text-right tabular">{formatMoney(l.value)}</TableCell>
                </TableRow>
              ))}
            </TableBody>
            <TableFooter>
              <TableRow>
                <TableCell colSpan={3}>Total at {formatDateTime(valuation.data.at)}</TableCell>
                <TableCell className="text-right tabular">{formatMoney(valuation.data.totalValue)}</TableCell>
              </TableRow>
            </TableFooter>
          </Table>
        </div>
      )}
    </>
  )
}
