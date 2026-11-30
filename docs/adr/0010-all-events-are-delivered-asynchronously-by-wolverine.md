# ADR-0010: All events are delivered asynchronously by Wolverine
Status: Accepted (Seminar 7)
## Context
Events (ADR-0009) run synchronously in the command transaction. An
800 ms marketing handler extends the request and the transaction, a
failing popularity handler rolls back a valid subscription activation,
and the welcome e-mail leaves even when the transaction rolls back.

Decision drivers, in priority order:
1. None of our reactions is part of the decision; what must be atomic
   belongs in the command.
2. Latency and throughput: reactions leave the request path.
3. Failure isolation, also inside a module.
4. Durability: a committed fact cannot disappear.
## Decision
All events, domain and integration, are delivered asynchronously by
Wolverine through durable local queues, stored in the same transaction
as the business data. Handlers run with inbox deduplication, are
idempotent on business keys, and retry with exponential backoff before
a message moves to the dead letter queue.
## Consequences
+ The publisher no longer waits for or fails with its subscribers.
+ A restart no longer loses a committed message.
− No reaction is atomic with the command any more.
− The system is eventually consistent and the UI has to say so.
− Delivery is at-least-once; every handler must tolerate duplicates.
− A flow spans time; debugging needs correlation and the dead letter queue.
