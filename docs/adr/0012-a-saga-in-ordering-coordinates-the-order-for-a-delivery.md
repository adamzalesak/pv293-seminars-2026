# ADR-0012: A saga in Ordering coordinates the order for a delivery
Status: Accepted (Seminar 7)
## Context
A due delivery needs stock, an order and a payment. Creating the order
charges the card before the order is saved, inside the database
transaction, and a retry charges again. A declined card is retried every
day without telling the customer. The payment result now arrives later
by webhook. Web checkout is a different flow: the customer is present
and pays by redirect.

Decision drivers, in priority order:
1. Correctness of a process across module and transaction boundaries.
2. Recoverability after partial failure or restart.
3. Explicit, testable compensation.
## Decision
Subscriptions publishes DeliveryDue and reacts to the outcome events;
it does not know who fulfils the delivery. SubscriptionOrderSaga in
Ordering starts on DeliveryDue and owns the process state,
correlated by DeliveryId: it reserves stock through a command to
Warehouse, places the order, charges the saved card and waits for the
payment result. The card is charged at most three times, a day apart,
while the customer is asked to update it. When the last attempt fails,
the saga releases the stock and cancels the order. An unknown payment
outcome is reconciled,
not compensated. Web checkout keeps its own flow.
## Consequences
+ Progress and recovery rules have an explicit owner.
+ Compensation is tested as business behaviour.
− More persisted state and failure paths to operate.
− Two different flows lead to an order.
− If nobody handles DeliveryDue, the delivery waits silently.
− The happy path is no longer readable as one call stack.
