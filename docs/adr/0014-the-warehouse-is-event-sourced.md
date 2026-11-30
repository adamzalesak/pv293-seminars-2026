# ADR-0014: The warehouse is event sourced
Status: Accepted (Seminar 8)
## Context
Every quarter the accountant needs the stock and its value at purchase
prices on a given day. She spends two days looking up roasters' invoices,
because the system keeps only the current quantity of each product and no
purchase price at all. Whatever was overwritten cannot be recovered; the
system can only start recording now, from her latest count.

Decision drivers, in priority order:
1. Historical correctness: the stock and its value at any moment since
   recording began.
2. One source of truth: the state cannot drift from the movements.
3. Domain fit: a warehouse speaks in receipts, reservations and releases.
## Decision
Warehouse, and only Warehouse, stores an append-only stream of movements
per product in Marten, in its own schema of the same PostgreSQL. Every
stream starts with StockCounted from the accountant's count; a receipt
carries the purchase price. The current stock is an inline snapshot saved
with the events; the valuation at a weighted average price and other views
are projections over the same events. Warehouse keeps its reservations in
Marten as documents, so the module has one persistence tool and one
transaction. A stream holds only references (order or delivery ids), never
a name or contact; personal data stays in modules where it can be deleted
or anonymised.

Considered: a column with the average price (answers only "now"), a
nightly snapshot of the stock (answers only the saved days) and a stock
ledger table next to the current stock. The ledger answers the
accountant too; it was rejected because the stock and the ledger are
written twice and can drift apart.
## Consequences
+ The stock and its value at any moment since recording began.
+ A new question is a new projection over events already recorded.
+ The stream version guards concurrent writes to one product.
− Events are kept forever; changing their shape needs versioning.
− Every question needs a projection, and projections need operating.
− An immutable log conflicts with deleting personal data, hence the
  references-only rule.
− Two persistence tools in one system: EF Core in the other modules,
  Marten in Warehouse.
