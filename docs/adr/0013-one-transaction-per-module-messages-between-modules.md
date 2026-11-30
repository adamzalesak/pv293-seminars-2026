# ADR-0013: One transaction per module, messages between modules
Status: Accepted (between Seminar 7 and 8)
## Context
With ADR-0011 every command and query is a Wolverine handler, and
Wolverine commits each handler in its own transaction, against one
DbContext. Six commands still write into another module synchronously:
creating a product adds a stock item, checkout and adding an order item
reserve stock, cancelling an order and removing an item release it, and
activating a subscription saves the customer's card in Ordering. Keeping
them atomic needs our own unit of work spanning all module DbContexts,
which is infrastructure we would own next to the framework.

Decision drivers, in priority order:
1. One execution model without infrastructure of our own.
2. A module owns its data and the transaction that changes it.
## Decision
A handler changes only its own module, in one transaction. Another
module is asked by a query message and changed only by a command message;
both run in that module's own transaction.
Reactions are events (ADR-0009, ADR-0010): Warehouse creates an empty
stock item when Catalog publishes that a product was created. A web order
is saved as Pending and announces OrderPlaced; Ordering then asks
Warehouse to reserve its goods, and the answer confirms the order or
rejects it. The order holds the state of this short process, so it needs
no saga of its own. An item the administrator adds is reserved
synchronously with InvokeAsync, as the last step that can say no. Goods
of a cancelled order or a removed item go back by a durable ReturnStock
message. The card belongs to the customer and is authorised only in
Ordering; activating a subscription only checks that it is there.
This refines ADR-0004 (one transaction per command holds inside a module)
and ADR-0012 (web checkout now waits for the stock by message too).
## Consequences
+ No unit of work of our own; the framework owns transactions and the outbox.
+ A module's data changes only in that module's handlers.
− A web order is Pending for a moment and can be paid only once confirmed.
− An item added synchronously and its reservation are not atomic: if the
  process dies between the two commits, the reservation stays.
− Code that reads another module must not expect it to be in its transaction.
− A customer without a card authorises one first, in a separate step.
