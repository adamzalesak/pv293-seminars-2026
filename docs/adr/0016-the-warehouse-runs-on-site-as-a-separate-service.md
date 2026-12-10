# ADR-0016: The warehouse runs on site as a separate service
Status: Accepted (Seminar 9)
Amends: ADR-0001 (one deployable system)
## Context
A three-hour internet outage stopped the warehouse: the staff work against
the shop in the cloud, so nothing could be picked or received, and the
courier left empty. A backup line makes an outage rarer; offline scanners
do not keep one shared stock for two people picking the same product, a
stock count and the reservations of orders.

Decision drivers, in priority order:
1. Availability of the warehouse without the internet.
2. Availability of the shop without the warehouse.
## Decision
The warehouse runs in the hall as its own service with its own database.
Messages between it and the shop go through RabbitMQ, which runs in the
cloud, with the outbox on both sides: while the hall is offline, the
warehouse's outgoing messages wait in its outbox and the incoming ones in
the broker. When the warehouse does not answer, the shop goes on without
it: the listing shows the stock last announced (ADR-0015), the detail shows
it as unknown and adding an item to an order fails with 503.
## Consequences
+ Staff keep working when the internet is down; messages wait.
+ The shop keeps selling when the warehouse is unreachable.
− Two deployments, a broker, and a network between modules.
− Each deployment keeps its own messages; the shop now in PostgreSQL.
− The product detail cannot always show stock.
